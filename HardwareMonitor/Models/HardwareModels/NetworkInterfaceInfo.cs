using System.Collections.Generic;

namespace HardwareMonitor.Models.HardwareModels
{
    /// <summary>
    /// 네트워크 인터페이스 정보 (서버 식별 및 네트워크 모니터링)
    /// </summary>
    public class NetworkInterfaceInfo
    {
        /// <summary>
        /// 주요 MAC 주소
        /// </summary>
        public string PrimaryMacAddress { get; set; } = string.Empty;
        /// <summary>
        /// 모든 MAC 주소
        /// </summary>
        public List<string> AllMacAddresses { get; set; } = new List<string>();
        /// <summary>
        /// 활성 IP 주소
        /// </summary>
        public List<string> ActiveIpAddresses { get; set; } = new List<string>();
        /// <summary>
        /// 호스트 이름
        /// </summary>
        public string HostName { get; set; } = string.Empty;
    }
}
