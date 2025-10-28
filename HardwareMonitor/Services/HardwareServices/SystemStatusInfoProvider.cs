using HardwareMonitor.Models.HardwareModels;
using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace HardwareMonitor.Services.HardwareServices
{
    /// <summary>
    /// 시스템 상태 정보를 제공하는 클래스
    /// </summary>
    public class SystemStatusInfoProvider : BaseHardwareInfoProvider<SystemStatusInfo>
    {
        // Windows API: GetTickCount64 - 시스템 시작 후 경과 시간(밀리초)을 반환
        [DllImport("kernel32.dll")]
        private static extern ulong GetTickCount64();

        protected override Task<SystemStatusInfo> CollectInfoAsync()
        {
            var systemInfo = new SystemStatusInfo();

            try
            {
                // 기본 시스템 정보
                systemInfo.ComputerName = Environment.MachineName;
                systemInfo.OperatingSystem = GetOperatingSystemInfo();
                systemInfo.Architecture = RuntimeInformation.OSArchitecture.ToString();

                // 부팅 시간 계산
                ulong tickCount = GetTickCount64();
                systemInfo.LastBootTime = DateTime.Now.AddMilliseconds(-(double)tickCount);
            }
            catch
            {
                // 오류 발생 시 기본값 유지
            }

            return Task.FromResult(systemInfo);
        }

        protected override bool ValidateHealth(SystemStatusInfo info, int maxUsagePercentage = 90, int minActiveCount = 1)
        {
            return info != null &&
                   !string.IsNullOrEmpty(info.ComputerName) &&
                   !string.IsNullOrEmpty(info.OperatingSystem) &&
                   info.LastBootTime > DateTime.MinValue &&
                   info.Uptime.TotalSeconds > 0;
        }

        private string GetOperatingSystemInfo()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    var version = Environment.OSVersion;
                    return $"Windows {version.Version.Major}.{version.Version.Minor} Build {version.Version.Build}";
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    return "Linux " + Environment.OSVersion.Version.ToString();
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    return "macOS " + Environment.OSVersion.Version.ToString();
                }
                else
                {
                    return Environment.OSVersion.ToString();
                }
            }
            catch
            {
                return "Unknown Operating System";
            }
        }
    }
}
