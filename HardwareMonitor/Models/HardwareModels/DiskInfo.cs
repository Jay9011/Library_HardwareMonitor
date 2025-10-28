using HardwareMonitor.Utils;

namespace HardwareMonitor.Models.HardwareModels
{
    /// <summary>
    /// 디스크 사용률 정보
    /// </summary>
    public class DiskInfo
    {
        /// <summary>
        /// 드라이브명
        /// </summary>
        public string DriveName { get; set; } = string.Empty;
        /// <summary>
        /// 총 용량
        /// </summary>
        public long TotalSizeBytes { get; set; }
        /// <summary>
        /// 사용 가능한 용량
        /// </summary>
        public long FreeSizeBytes { get; set; }
        /// <summary>
        /// 사용 중인 용량
        /// </summary>
        public long UsedSizeBytes => TotalSizeBytes - FreeSizeBytes;
        /// <summary>
        /// 총 용량 문자열 포맷팅
        /// </summary>
        public string TotalSizeFormatted => TotalSizeBytes.ToStorageString();
        /// <summary>
        /// 사용 중인 용량 문자열 포맷팅
        /// </summary>
        public string UsedSizeFormatted => UsedSizeBytes.ToStorageString();
        /// <summary>
        /// 사용 가능한 용량 문자열 포맷팅
        /// </summary>
        public string FreeSizeFormatted => FreeSizeBytes.ToStorageString();
        /// <summary>
        /// 사용 중인 용량 퍼센테이지
        /// </summary>
        public double UsagePercentage => TotalSizeBytes > 0 ? (double)UsedSizeBytes / TotalSizeBytes * 100 : 0;
    }
}
