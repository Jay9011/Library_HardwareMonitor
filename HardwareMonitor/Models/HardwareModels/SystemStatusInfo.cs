using System;

namespace HardwareMonitor.Models.HardwareModels
{
    /// <summary>
    /// 시스템 상태 정보
    /// </summary>
    public class SystemStatusInfo
    {
        /// <summary>
        /// 컴퓨터명
        /// </summary>
        public string ComputerName { get; set; } = string.Empty;
        /// <summary>
        /// 운영체제
        /// </summary>
        public string OperatingSystem { get; set; } = string.Empty;
        /// <summary>
        /// 아키텍처
        /// </summary>
        public string Architecture { get; set; } = string.Empty;
        /// <summary>
        /// 부팅 시간
        /// </summary>
        public DateTime LastBootTime { get; set; }
        /// <summary>
        /// 가동 시간
        /// </summary>
        public TimeSpan Uptime => DateTime.Now - LastBootTime;
    }
}
