using HardwareMonitor.Interfaces;
using HardwareMonitor.Models;
using HardwareMonitor.Models.HardwareModels;
using HardwareMonitor.Services.HardwareServices;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HardwareMonitor
{
    /// <summary>
    /// 통합 하드웨어 모니터링 서비스
    /// </summary>
    public class HardwareMonitorService : IHardwareMonitorService
    {
        private readonly Lazy<IHardwareInfoProvider<CPUInfo>> _cpuProvider;
        private readonly Lazy<IHardwareInfoProvider<MemoryInfo>> _memoryProvider;
        private readonly Lazy<IHardwareInfoProvider<List<DiskInfo>>> _diskProvider;
        private readonly Lazy<IHardwareInfoProvider<NetworkInterfaceInfo>> _networkProvider;
        private readonly Lazy<IHardwareInfoProvider<SystemStatusInfo>> _systemProvider;
        private bool _disposed = false;

        public HardwareMonitorService()
        {
            _cpuProvider = new Lazy<IHardwareInfoProvider<CPUInfo>>(() => new CpuInfoProvider());
            _memoryProvider = new Lazy<IHardwareInfoProvider<MemoryInfo>>(() => new MemoryUsageInfoProvider());
            _diskProvider = new Lazy<IHardwareInfoProvider<List<DiskInfo>>>(() => new DiskInfoProvider());
            _networkProvider = new Lazy<IHardwareInfoProvider<NetworkInterfaceInfo>>(() => new NetworkInterfaceInfoProvider());
            _systemProvider = new Lazy<IHardwareInfoProvider<SystemStatusInfo>>(() => new SystemStatusInfoProvider());
        }

        public async Task<HardwareInfo> GetCompleteHardwareInfoAsync()
        {
            var hardwareInfo = new HardwareInfo();

            try
            {
                // 모든 하드웨어 정보를 병렬로 수집
                var cpuTask = _cpuProvider.Value.GetInfoAsync();
                var memoryTask = _memoryProvider.Value.GetInfoAsync();
                var diskTask = _diskProvider.Value.GetInfoAsync();
                var networkTask = _networkProvider.Value.GetInfoAsync();
                var systemTask = _systemProvider.Value.GetInfoAsync();

                await Task.WhenAll(cpuTask, memoryTask, diskTask, networkTask, systemTask).ConfigureAwait(false);

                hardwareInfo.CPUUsage = await cpuTask.ConfigureAwait(false);
                hardwareInfo.MemoryUsage = await memoryTask.ConfigureAwait(false);
                hardwareInfo.DiskUsages = await diskTask.ConfigureAwait(false);
                hardwareInfo.NetworkInterface = await networkTask.ConfigureAwait(false);
                hardwareInfo.SystemStatus = await systemTask.ConfigureAwait(false);
            }
            catch
            {
                // 오류 발생 시 부분적으로 수집된 정보 또는 기본값 반환
            }

            return hardwareInfo;
        }

        public IHardwareInfoProvider<CPUInfo> GetCpuProvider()
        {
            return _cpuProvider.Value;
        }

        public IHardwareInfoProvider<MemoryInfo> GetMemoryProvider()
        {
            return _memoryProvider.Value;
        }

        public IHardwareInfoProvider<List<DiskInfo>> GetDiskProvider()
        {
            return _diskProvider.Value;
        }

        public IHardwareInfoProvider<NetworkInterfaceInfo> GetNetworkProvider()
        {
            return _networkProvider.Value;
        }

        public IHardwareInfoProvider<SystemStatusInfo> GetSystemProvider()
        {
            return _systemProvider.Value;
        }

        /// <summary>
        /// 모든 Provider의 리소스를 정리하는 Dispose 패턴
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // 모든 Provider Dispose (Lazy가 생성되었을 때만)
                    if (_cpuProvider.IsValueCreated)
                        _cpuProvider.Value?.Dispose();

                    if (_memoryProvider.IsValueCreated)
                        _memoryProvider.Value?.Dispose();

                    if (_diskProvider.IsValueCreated)
                        _diskProvider.Value?.Dispose();

                    if (_networkProvider.IsValueCreated)
                        _networkProvider.Value?.Dispose();

                    if (_systemProvider.IsValueCreated)
                        _systemProvider.Value?.Dispose();
                }
                _disposed = true;
            }
        }

        /// <summary>
        /// IDisposable 구현
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
