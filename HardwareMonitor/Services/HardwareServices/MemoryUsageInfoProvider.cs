using HardwareMonitor.Models.HardwareModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace HardwareMonitor.Services.HardwareServices
{
    /// <summary>
    /// 메모리 사용률 정보를 제공하는 클래스
    /// </summary>
    public class MemoryUsageInfoProvider : BaseHardwareInfoProvider<MemoryInfo>
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;

            public MEMORYSTATUSEX()
            {
                dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            }
        }

        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        protected override Task<MemoryInfo> CollectInfoAsync()
        {
            var memoryInfo = new MemoryInfo();

            try
            {
                // Windows API를 사용하여 메모리 정보 수집
                var memStatus = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(memStatus))
                {
                    memoryInfo.TotalMemoryBytes = (long)memStatus.ullTotalPhys;
                    memoryInfo.AvailableMemoryBytes = (long)memStatus.ullAvailPhys;

                    // 사용 가능한 메모리가 총 메모리보다 클 수 없도록 보정
                    if (memoryInfo.AvailableMemoryBytes > memoryInfo.TotalMemoryBytes)
                    {
                        memoryInfo.AvailableMemoryBytes = memoryInfo.TotalMemoryBytes;
                    }
                }
                else
                {
                    // API 호출 실패 시 기본값 사용
                    memoryInfo.TotalMemoryBytes = 0;
                    memoryInfo.AvailableMemoryBytes = 0;
                }
            }
            catch
            {
                // 오류 발생 시 안전한 기본값 설정
                memoryInfo.TotalMemoryBytes = 0;
                memoryInfo.AvailableMemoryBytes = 0;
            }

            return Task.FromResult(memoryInfo);
        }

        protected override bool ValidateHealth(MemoryInfo info, int maxUsagePercentage = 90, int minActiveCount = 1)
        {
            return info != null &&
                   info.TotalMemoryBytes > 0 &&
                   info.AvailableMemoryBytes >= 0 &&
                   info.UsagePercentage >= 0 &&
                   info.UsagePercentage <= maxUsagePercentage;
        }
    }
}
