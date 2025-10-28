using HardwareMonitor.Models.HardwareModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace HardwareMonitor.Models
{
    public class HardwareInfo_Simple
    {
        public string ComputerName { get; set; } = string.Empty;
        public string OperatingSystem { get; set; } = string.Empty;
        public string Architecture { get; set; } = string.Empty;
        public string ProcessorName { get; set; } = string.Empty;
        public long TotalMemoryBytes { get; set; }
        public List<DiskInfo_Simple> DiskUsages { get; set; } = new List<DiskInfo_Simple>();
        public string PrimaryMacAddress { get; set; } = string.Empty;
    }
}
