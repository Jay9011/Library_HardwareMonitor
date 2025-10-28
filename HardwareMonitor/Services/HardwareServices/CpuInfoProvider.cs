using HardwareMonitor.Models.HardwareModels;
using System;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Threading;
using System.Threading.Tasks;

namespace HardwareMonitor.Services.HardwareServices
{
    /// <summary>
    /// CPU 사용률 정보를 제공하는 클래스
    /// 평균 사용률은 외부에서 계산하여 설정하는 방식으로 사용
    /// </summary>
    public class CpuInfoProvider : BaseHardwareInfoProvider<CPUInfo>
    {
        private volatile PerformanceCounter _cpuCounter;
        private readonly SemaphoreSlim _initLock = new SemaphoreSlim(1, 1);
        private readonly Task _initializationTask;
        private int? _physicalCoreCount = null;
        private readonly object _coreCountLock = new object();

        public CpuInfoProvider()
        {
            // 백그라운드에서 PerformanceCounter 초기화 (1초 지연 포함)
            _initializationTask = Task.Run(async () =>
            {
                await _initLock.WaitAsync().ConfigureAwait(false);
                try
                {
                    if (_cpuCounter == null && !_disposed)
                    {
                        var counter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                        counter.NextValue(); // baseline 설정
                        await Task.Delay(1000).ConfigureAwait(false);
                        _cpuCounter = counter;
                    }
                }
                catch
                {
                    // 초기화 실패 시 _cpuCounter는 null로 유지
                    // 나중에 GetCpuUsagePercentageAsync에서 재시도
                }
                finally
                {
                    _initLock.Release();
                }
            });
        }

        protected override async Task<CPUInfo> CollectInfoAsync()
        {
            var cpuInfo = new CPUInfo
            {
                // 논리, 물리 코어 개수
                LogicalCores = Environment.ProcessorCount,
                PhysicalCores = GetPhysicalCoreCount(),

                // 프로세서 이름
                ProcessorName = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "Unknown Processor",

                // CPU 사용률 계산
                UsagePercentage = await GetCpuUsagePercentageAsync().ConfigureAwait(false)
            };

            return cpuInfo;
        }

        protected override bool ValidateHealth(CPUInfo info, int maxUsagePercentage = 90, int minActiveCount = 1)
        {
            return info != null &&
                   info.PhysicalCores > 0 &&
                   info.LogicalCores > 0 &&
                   info.UsagePercentage >= 0 &&
                   info.UsagePercentage <= maxUsagePercentage;
        }

        /// <summary>
        /// 물리 코어 개수를 WMI를 통해 가져옴 (캐싱 적용)
        /// </summary>
        private int GetPhysicalCoreCount()
        {
            // 캐시된 값이 있으면 반환 (빠른 경로)
            if (_physicalCoreCount.HasValue)
                return _physicalCoreCount.Value;

            // lock을 사용하여 한 번만 조회
            lock (_coreCountLock)
            {
                // Double-checked locking
                if (_physicalCoreCount.HasValue)
                    return _physicalCoreCount.Value;

                try
                {
                    using (var searcher = new ManagementObjectSearcher("SELECT NumberOfCores FROM Win32_Processor"))
                    {
                        var cores = searcher.Get()
                            .Cast<ManagementObject>()
                            .Sum(item => Convert.ToInt32(item["NumberOfCores"]));

                        _physicalCoreCount = cores > 0 ? cores : Environment.ProcessorCount;
                        return _physicalCoreCount.Value;
                    }
                }
                catch
                {
                    // 오류 발생 시 논리 프로세서 개수 반환 (fallback)
                    _physicalCoreCount = Environment.ProcessorCount;
                    return _physicalCoreCount.Value;
                }
            }
        }

        /// <summary>
        /// CPU 사용률 측정
        /// </summary>
        /// <returns>CPU 사용률</returns>
        private async Task<double> GetCpuUsagePercentageAsync()
        {
            // 초기화 완료 대기 (이미 완료되었으면 즉시 반환)
            if (_initializationTask != null && !_initializationTask.IsCompleted)
            {
                try
                {
                    await _initializationTask.ConfigureAwait(false);
                }
                catch
                {
                    // 초기화 실패 시 계속 진행 (아래에서 재시도)
                }
            }

            // 로컬 복사본으로 thread-safe read
            var counter = _cpuCounter;

            // 빠른 경로: 이미 초기화되었으면 lock 없이 즉시 반환
            if (counter != null)
            {
                try
                {
                    return Math.Round(counter.NextValue(), 2);
                }
                catch
                {
                    // 오류 발생 시 counter를 재설정
                    await _initLock.WaitAsync().ConfigureAwait(false);
                    try
                    {
                        // 여전히 같은 counter인 경우에만 null로 설정
                        if (_cpuCounter == counter)
                        {
                            _cpuCounter?.Dispose();
                            _cpuCounter = null;
                        }
                    }
                    finally
                    {
                        _initLock.Release();
                    }

                    return 0.0;
                }
            }

            // 느린 경로: 초기화 필요 (비동기 안전 초기화)
            await _initLock.WaitAsync().ConfigureAwait(false);
            try
            {
                // Double-checked locking
                counter = _cpuCounter;
                if (counter != null)
                {
                    return Math.Round(counter.NextValue(), 2);
                }

                // Disposed 상태면 초기화하지 않음
                if (_disposed)
                {
                    return 0.0;
                }

                PerformanceCounter newCounter = null;
                try
                {
                    newCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                    newCounter.NextValue(); // baseline 설정
                    await Task.Delay(1000).ConfigureAwait(false);

                    // 모든 초기화 성공 후 할당
                    _cpuCounter = newCounter;
                    return Math.Round(_cpuCounter.NextValue(), 2);
                }
                catch
                {
                    // 부분적으로 초기화된 counter 정리
                    newCounter?.Dispose();
                    return 0.0;
                }
            }
            finally
            {
                _initLock.Release();
            }
        }

        /// <summary>
        /// PerformanceCounter와 SemaphoreSlim을 Dispose하여 리소스 정리
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 진행 중인 초기화 작업이 완료될 때까지 대기
                try
                {
                    _initializationTask?.Wait(TimeSpan.FromSeconds(2));
                }
                catch
                {
                    // 타임아웃 또는 실패 시 무시
                }

                // Lock을 획득하여 안전하게 정리
                _initLock?.Wait(TimeSpan.FromSeconds(1));
                try
                {
                    _cpuCounter?.Dispose();
                    _cpuCounter = null;
                }
                finally
                {
                    _initLock?.Release();
                }

                // SemaphoreSlim 정리
                _initLock?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
