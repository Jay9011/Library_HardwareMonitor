namespace HardwareMonitor.Utils
{
    /// <summary>
    /// 저장 용량 관련 확장 메서드 (StorageFormatUtils 필요)
    /// </summary>
    public static class StorageExtensions
    {
        /// <summary>
        /// long 값을 용량 문자열로 변환 (자동 단위 선택)
        /// </summary>
        public static string ToStorageString(this long bytes, int decimalPlaces = 2)
        {
            return StorageFormatUtils.FormatBytes(bytes, new StorageFormatOptions
            {
                DecimalPlaces = decimalPlaces
            });
        }

        /// <summary>
        /// long 값을 상세 옵션으로 용량 문자열로 변환
        /// </summary>
        public static string ToStorageString(this long bytes, StorageFormatOptions options)
        {
            return StorageFormatUtils.FormatBytes(bytes, options);
        }

        /// <summary>
        /// 특정 단위로 강제 표시 (타입 안전)
        /// </summary>
        /// <param name="bytes">바이트 수</param>
        /// <param name="forceUnit">강제할 단위 타입</param>
        /// <param name="decimalPlaces">소수점 자릿수</param>
        /// <returns>강제 단위로 포맷된 문자열</returns>
        public static string ToStorageString(this long bytes, UnitType forceUnit, int decimalPlaces = 2)
        {
            return StorageFormatUtils.FormatBytes(bytes, forceUnit, decimalPlaces);
        }

        /// <summary>
        /// KB 단위로 강제 표시 (기존 호환성)
        /// </summary>
        public static string ToKB(this long bytes, int decimalPlaces = 2)
        {
            return bytes.ToStorageString(UnitType.KB, decimalPlaces);
        }

        /// <summary>
        /// MB 단위로 강제 표시 (기존 호환성)
        /// </summary>
        public static string ToMB(this long bytes, int decimalPlaces = 2)
        {
            return bytes.ToStorageString(UnitType.MB, decimalPlaces);
        }

        /// <summary>
        /// GB 단위로 강제 표시 (기존 호환성)
        /// </summary>
        public static string ToGB(this long bytes, int decimalPlaces = 2)
        {
            return bytes.ToStorageString(UnitType.GB, decimalPlaces);
        }

        /// <summary>
        /// TB 단위로 강제 표시 (기존 호환성)
        /// </summary>
        public static string ToTB(this long bytes, int decimalPlaces = 2)
        {
            return bytes.ToStorageString(UnitType.TB, decimalPlaces);
        }

        /// <summary>
        /// KiB 단위로 강제 표시 (IEC 표준)
        /// </summary>
        public static string ToKiB(this long bytes, int decimalPlaces = 2)
        {
            return bytes.ToStorageString(UnitType.KiB, decimalPlaces);
        }

        /// <summary>
        /// MiB 단위로 강제 표시 (IEC 표준)
        /// </summary>
        public static string ToMiB(this long bytes, int decimalPlaces = 2)
        {
            return bytes.ToStorageString(UnitType.MiB, decimalPlaces);
        }

        /// <summary>
        /// GiB 단위로 강제 표시 (IEC 표준)
        /// </summary>
        public static string ToGiB(this long bytes, int decimalPlaces = 2)
        {
            return bytes.ToStorageString(UnitType.GiB, decimalPlaces);
        }

        /// <summary>
        /// TiB 단위로 강제 표시 (IEC 표준)
        /// </summary>
        public static string ToTiB(this long bytes, int decimalPlaces = 2)
        {
            return bytes.ToStorageString(UnitType.TiB, decimalPlaces);
        }

        /// <summary>
        /// 사용률을 포함한 용량 문자열로 변환
        /// </summary>
        public static string ToUsageString(this long usedBytes, long totalBytes)
        {
            return StorageFormatUtils.FormatUsageWithPercentage(usedBytes, totalBytes);
        }

        /// <summary>
        /// 사용률을 포함한 용량 문자열로 변환
        /// </summary>
        public static string ToUsageString(this long usedBytes, long totalBytes, StorageFormatOptions options)
        {
            return StorageFormatUtils.FormatUsageWithPercentage(usedBytes, totalBytes, options);
        }
    }
}
