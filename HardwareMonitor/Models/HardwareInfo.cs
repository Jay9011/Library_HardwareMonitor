using HardwareMonitor.Models.HardwareModels;
using System;
using System.Collections.Generic;

namespace HardwareMonitor.Models
{
    /// <summary>
    /// 웹서버 리소스 모니터링을 위한 종합 하드웨어 정보
    /// </summary>
    public class HardwareInfo
    {
        public CPUInfo CPUUsage { get; set; } = new CPUInfo();
        public MemoryInfo MemoryUsage { get; set; } = new MemoryInfo();
        public List<DiskInfo> DiskUsages { get; set; } = new List<DiskInfo>();
        public NetworkInterfaceInfo NetworkInterface { get; set; } = new NetworkInterfaceInfo();
        public SystemStatusInfo SystemStatus { get; set; } = new SystemStatusInfo();
        public DateTime CollectedAt { get; set; } = DateTime.UtcNow;
    }
}
