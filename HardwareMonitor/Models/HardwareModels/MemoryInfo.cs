using HardwareMonitor.Utils;

namespace HardwareMonitor.Models.HardwareModels
{
    /// <summary>
    /// 메모리 사용률 정보
    /// </summary>
    public class MemoryInfo
    {
        /// <summary>
        /// 총 메모리 용량
        /// </summary>
        public long TotalMemoryBytes { get; set; }
        /// <summary>
        /// 사용 가능한 메모리 용량
        /// </summary>
        public long AvailableMemoryBytes { get; set; }
        /// <summary>
        /// 사용 중인 메모리 용량
        /// </summary>
        public long UsedMemoryBytes => TotalMemoryBytes - AvailableMemoryBytes;
        /// <summary>
        /// 총 메모리 용량 문자열 포맷팅
        /// </summary>
        public string TotalMemoryFormatted => TotalMemoryBytes.ToStorageString();
        /// <summary>
        /// 사용 중인 메모리 용량 문자열 포맷팅
        /// </summary>
        public string UsedMemoryFormatted => UsedMemoryBytes.ToStorageString();
        /// <summary>
        /// 사용 가능한 메모리 용량 문자열 포맷팅
        /// </summary>
        public string AvailableMemoryFormatted => AvailableMemoryBytes.ToStorageString();
        /// <summary>
        /// 사용 중인 메모리 용량 퍼센테이지
        /// </summary>
        public double UsagePercentage => TotalMemoryBytes > 0 ? (double)UsedMemoryBytes / TotalMemoryBytes * 100 : 0;
    }
}
