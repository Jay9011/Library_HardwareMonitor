namespace HardwareMonitor.Models.HardwareModels
{
    /// <summary>
    /// CPU 사용률 정보
    /// </summary>
    public class CPUInfo
    {
        /// <summary>
        /// 프로세서 이름
        /// </summary>
        public string ProcessorName { get; set; } = string.Empty;
        /// <summary>
        /// 물리 코어
        /// </summary>
        public int PhysicalCores { get; set; }
        /// <summary>
        /// 논리 코어
        /// </summary>
        public int LogicalCores { get; set; }
        /// <summary>
        /// 현재 CPU 사용률
        /// </summary>
        public double UsagePercentage { get; set; }
        /// <summary>
        /// 평균 CPU 사용률
        /// </summary>
        public double AverageUsagePercentage { get; set; }
    }
}
