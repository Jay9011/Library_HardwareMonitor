using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace HardwareMonitor.Utils
{
    /// <summary>
    /// 저장 용량 단위를 정의하는 열거형
    /// </summary>
    public enum UnitType
    {
        /// <summary>
        /// 바이트 (B)
        /// </summary>
        [Description("B")]
        Bytes,
        /// <summary>
        /// 킬로바이트 (KB) - Binary 1024 기반
        /// </summary>
        [Description("KB")]
        KB,
        /// <summary>
        /// 메가바이트 (MB) - Binary 1024 기반
        /// </summary>
        [Description("MB")]
        MB,
        /// <summary>
        /// 기가바이트 (GB) - Binary 1024 기반
        /// </summary>
        [Description("GB")]
        GB,
        /// <summary>
        /// 테라바이트 (TB) - Binary 1024 기반
        /// </summary>
        [Description("TB")]
        TB,
        /// <summary>
        /// 페타바이트 (PB) - Binary 1024 기반
        /// </summary>
        [Description("PB")]
        PB,
        /// <summary>
        /// 킬로바이트 (kB) - Decimal 1000 기반
        /// </summary>
        [Description("kB")]
        kB_Decimal,
        /// <summary>
        /// 메가바이트 (MB) - Decimal 1000 기반
        /// </summary>
        [Description("MB")]
        MB_Decimal,
        /// <summary>
        /// 기가바이트 (GB) - Decimal 1000 기반
        /// </summary>
        [Description("GB")]
        GB_Decimal,
        /// <summary>
        /// 테라바이트 (TB) - Decimal 1000 기반
        /// </summary>
        [Description("TB")]
        TB_Decimal,
        /// <summary>
        /// 키비바이트 (KiB) - IEC 표준
        /// </summary>
        [Description("KiB")]
        KiB,
        /// <summary>
        /// 메비바이트 (MiB) - IEC 표준
        /// </summary>
        [Description("MiB")]
        MiB,
        /// <summary>
        /// 기비바이트 (GiB) - IEC 표준
        /// </summary>
        [Description("GiB")]
        GiB,
        /// <summary>
        /// 테비바이트 (TiB) - IEC 표준
        /// </summary>
        [Description("TiB")]
        TiB
    }

    /// <summary>
    /// 저장 용량 표시 세부 옵션
    /// </summary>
    public class StorageFormatOptions
    {
        /// <summary>
        /// 소수점 자릿수 (기본값: 2)
        /// </summary>
        public int DecimalPlaces { get; set; } = 2;
        /// <summary>
        /// 단위와 숫자 사이에 공백 추가 여부 (기본값: true)
        /// </summary>
        public bool AddSpaceBetweenValueAndUnit { get; set; } = true;
        /// <summary>
        /// 0 바이트일 때 표시할 문자열 (기본값: "0 B")
        /// </summary>
        public string ZeroBytesText { get; set; } = "0 B";
        /// <summary>
        /// 1024 미만일 때 바이트 단위로 표시 여부 (기본값: true)
        /// </summary>
        public bool ShowBytesForSmallValues { get; set; } = true;
        /// <summary>
        /// 강제로 사용할 특정 단위 (null이면 자동 선택)
        /// </summary>
        public UnitType? ForceUnit { get; set; } = null;
    }

    /// <summary>
    /// 저장 용량 포맷팅 관련 유틸리티 클래스
    /// </summary>
    public static class StorageFormatUtils
    {
        // 단위 배수 상수
        private const long BINARY_BASE = 1024;
        private const long DECIMAL_BASE = 1000;

        // 성능 최적화를 위한 캐시
        private static readonly Dictionary<UnitType, double> _unitMultipliers;
        private static readonly Dictionary<UnitType, string> _unitStringCache;
        private static readonly StorageFormatOptions _defaultOptions;
        private static readonly UnitType[] _binaryUnits;

        // 정적 생성자에서 캐시 초기화
        static StorageFormatUtils()
        {
            // 단위 승수 사전 계산
            _unitMultipliers = new Dictionary<UnitType, double>
            {
                [UnitType.Bytes] = 1,
                // Binary 1024 기반
                [UnitType.KB] = BINARY_BASE,
                [UnitType.MB] = Math.Pow(BINARY_BASE, 2),
                [UnitType.GB] = Math.Pow(BINARY_BASE, 3),
                [UnitType.TB] = Math.Pow(BINARY_BASE, 4),
                [UnitType.PB] = Math.Pow(BINARY_BASE, 5),
                // Decimal 1000 기반
                [UnitType.kB_Decimal] = DECIMAL_BASE,
                [UnitType.MB_Decimal] = Math.Pow(DECIMAL_BASE, 2),
                [UnitType.GB_Decimal] = Math.Pow(DECIMAL_BASE, 3),
                [UnitType.TB_Decimal] = Math.Pow(DECIMAL_BASE, 4),
                // IEC Binary 1024 기반
                [UnitType.KiB] = BINARY_BASE,
                [UnitType.MiB] = Math.Pow(BINARY_BASE, 2),
                [UnitType.GiB] = Math.Pow(BINARY_BASE, 3),
                [UnitType.TiB] = Math.Pow(BINARY_BASE, 4)
            };

            // 단위 문자열 사전 캐싱
            _unitStringCache = new Dictionary<UnitType, string>();
            foreach (UnitType unitType in Enum.GetValues(typeof(UnitType)))
            {
                var field = unitType.GetType().GetField(unitType.ToString());
                var attribute = field?.GetCustomAttributes(typeof(DescriptionAttribute), false)
                                      .FirstOrDefault() as DescriptionAttribute;
                _unitStringCache[unitType] = attribute?.Description ?? unitType.ToString();
            }

            // 기본 옵션 재사용
            _defaultOptions = new StorageFormatOptions();

            // Binary 단위 배열
            _binaryUnits = new[]
            {
                UnitType.Bytes,
                UnitType.KB,
                UnitType.MB,
                UnitType.GB,
                UnitType.TB,
                UnitType.PB
            };
        }

        /// <summary>
        /// 기본 옵션으로 바이트를 포맷된 문자열로 변환
        /// </summary>
        /// <param name="bytes">바이트 수</param>
        /// <returns>포맷된 용량 문자열</returns>
        public static string FormatBytes(long bytes)
        {
            return FormatBytes(bytes, _defaultOptions);
        }

        /// <summary>
        /// 지정된 단위로 바이트를 포맷된 문자열로 변환
        /// </summary>
        /// <param name="bytes">바이트 수</param>
        /// <param name="unitType">사용할 단위 타입</param>
        /// <param name="decimalPlaces">소수점 자릿수</param>
        /// <returns>포맷된 용량 문자열</returns>
        public static string FormatBytes(long bytes, UnitType unitType, int decimalPlaces = 2)
        {
            return FormatBytes(bytes, new StorageFormatOptions
            {
                ForceUnit = unitType,
                DecimalPlaces = decimalPlaces
            });
        }

        /// <summary>
        /// 상세 옵션으로 바이트를 포맷된 문자열로 변환
        /// </summary>
        /// <param name="bytes">바이트 수</param>
        /// <param name="options">포맷 옵션</param>
        /// <returns>포맷된 용량 문자열</returns>
        public static string FormatBytes(long bytes, StorageFormatOptions options)
        {
            if (bytes == 0)
                return options.ZeroBytesText;

            if (bytes < 0)
                return "-" + FormatBytes(-bytes, options);

            // 강제 단위가 지정된 경우
            if (options.ForceUnit.HasValue)
            {
                return FormatBytesWithForceUnit(bytes, options.ForceUnit.Value, options);
            }

            // 자동 단위 선택 (Binary 기본값)
            var selectedUnit = SelectOptimalUnit(bytes, options);
            var unitString = GetUnitString(selectedUnit);
            var normalizedValue = NormalizeToUnit(bytes, selectedUnit);

            return FormatWithUnit(normalizedValue, unitString, options);
        }

        /// <summary>
        /// 단위별 용량을 바이트로 변환
        /// </summary>
        /// <param name="value">값</param>
        /// <param name="unitType">단위 타입</param>
        /// <returns>바이트 수</returns>
        public static long ConvertToBytes(double value, UnitType unitType)
        {
            if (_unitMultipliers.TryGetValue(unitType, out var multiplier))
            {
                return (long)(value * multiplier);
            }

            throw new ArgumentException($"지원되지 않는 단위 타입입니다: {unitType}");
        }


        /// <summary>
        /// 용량 비교를 위한 정규화된 값 반환
        /// </summary>
        /// <param name="bytes">바이트 수</param>
        /// <param name="targetUnitType">대상 단위 타입</param>
        /// <returns>정규화된 값</returns>
        public static double NormalizeToUnit(long bytes, UnitType targetUnitType)
        {
            if (bytes == 0) return 0;

            if (_unitMultipliers.TryGetValue(targetUnitType, out var multiplier))
            {
                return bytes / multiplier;
            }

            throw new ArgumentException($"지원되지 않는 단위 타입입니다: {targetUnitType}");
        }

        /// <summary>
        /// 사용량/전체 비율을 포맷팅
        /// </summary>
        /// <param name="usedBytes">사용된 용량</param>
        /// <param name="totalBytes">전체 용량</param>
        /// <returns>사용량/전체 비율의 문자열</returns>
        public static string FormatUsageRatio(long usedBytes, long totalBytes)
        {
            return FormatUsageRatio(usedBytes, totalBytes, _defaultOptions);
        }

        /// <summary>
        /// 두 용량을 비교하여 더 적절한 형태로 포맷
        /// </summary>
        /// <param name="usedBytes">사용된 용량</param>
        /// <param name="totalBytes">전체 용량</param>
        /// <param name="options">포맷 옵션</param>
        /// <returns>사용량/전체 형태의 문자열</returns>
        public static string FormatUsageRatio(long usedBytes, long totalBytes, StorageFormatOptions options)
        {
            var usedFormatted = FormatBytes(usedBytes, options);
            var totalFormatted = FormatBytes(totalBytes, options);

            return $"{usedFormatted} / {totalFormatted}";
        }

        /// <summary>
        /// 사용량/전체 비율을 포맷팅
        /// </summary>
        /// <param name="usedBytes">사용된 용량</param>
        /// <param name="totalBytes">전체 용량</param>
        /// <returns>사용량/전체 비율의 문자열</returns>
        public static string FormatUsageWithPercentage(long usedBytes, long totalBytes)
        {
            return FormatUsageWithPercentage(usedBytes, totalBytes, _defaultOptions);
        }

        /// <summary>
        /// 사용률 퍼센테이지와 함께 용량 표시
        /// </summary>
        /// <param name="usedBytes">사용된 용량</param>
        /// <param name="totalBytes">전체 용량</param>
        /// <param name="options">포맷 옵션</param>
        /// <returns>사용량 (퍼센테이지) 형태의 문자열</returns>
        public static string FormatUsageWithPercentage(long usedBytes, long totalBytes, StorageFormatOptions options)
        {
            var usedFormatted = FormatBytes(usedBytes, options);
            var percentage = totalBytes > 0 ? (double)usedBytes / totalBytes * 100 : 0;

            return $"{usedFormatted} ({percentage:F1}%)";
        }

        /// <summary>
        /// 강제 단위로 포맷팅
        /// </summary>
        /// <param name="bytes">바이트 수</param>
        /// <param name="forceUnit">강제할 단위</param>
        /// <param name="options">포맷 옵션</param>
        /// <returns>포맷된 문자열</returns>
        private static string FormatBytesWithForceUnit(long bytes, UnitType forceUnit, StorageFormatOptions options)
        {
            var unitString = GetUnitString(forceUnit);
            var normalizedValue = NormalizeToUnit(bytes, forceUnit);
            return FormatWithUnit(normalizedValue, unitString, options);
        }

        /// <summary>
        /// 바이트 크기에 따라 최적의 단위를 자동 선택
        /// </summary>
        /// <param name="bytes">바이트 수</param>
        /// <param name="options">포맷 옵션</param>
        /// <returns>최적의 단위 타입</returns>
        private static UnitType SelectOptimalUnit(long bytes, StorageFormatOptions options)
        {
            // 1024 미만은 바이트로 표시 (옵션에 따라)
            if (options.ShowBytesForSmallValues && bytes < BINARY_BASE)
            {
                return UnitType.Bytes;
            }

            double size = bytes;
            int unitIndex = 0;

            while (size >= BINARY_BASE && unitIndex < _binaryUnits.Length - 1)
            {
                size /= BINARY_BASE;
                unitIndex++;
            }

            return _binaryUnits[unitIndex];
        }

        /// <summary>
        /// UnitType에서 캐시된 단위 문자열 반환
        /// </summary>
        /// <param name="unitType">단위 타입</param>
        /// <returns>단위 문자열</returns>
        private static string GetUnitString(UnitType unitType)
        {
            return _unitStringCache.TryGetValue(unitType, out var unitString)
                ? unitString
                : unitType.ToString();
        }

        /// <summary>
        /// 값과 단위를 결합하여 최종 문자열 생성
        /// </summary>
        private static string FormatWithUnit(double value, string unit, StorageFormatOptions options)
        {
            string formattedValue;

            // 바이트 단위이고 정수인 경우 소수점 없이 표시
            if (unit == "B" && value == Math.Floor(value))
            {
                formattedValue = ((long)value).ToString();
            }
            else
            {
                formattedValue = value.ToString($"F{options.DecimalPlaces}");
            }

            string separator = options.AddSpaceBetweenValueAndUnit ? " " : "";
            return $"{formattedValue}{separator}{unit}";
        }
    }
}
