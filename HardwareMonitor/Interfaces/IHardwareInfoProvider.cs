using System;
using System.Threading.Tasks;

namespace HardwareMonitor.Interfaces
{
    /// <summary>
    /// 하드웨어 정보 제공을 위한 제네릭 기반 인터페이스
    /// </summary>
    /// <typeparam name="T">하드웨어 정보 타입</typeparam>
    public interface IHardwareInfoProvider<T> : IDisposable where T : class
    {
        /// <summary>
        /// 하드웨어 정보를 수집
        /// </summary>
        /// <returns>하드웨어 정보 객체</returns>
        Task<T> GetInfoAsync();

        /// <summary>
        /// 하드웨어 상태가 정상인지 확인
        /// </summary>
        /// <param name="maxUsagePercentage">최대 사용률 임계값 (기본값: 90)</param>
        /// <param name="minActiveCount">최소 활성 개수 임계값 (기본값: 1)</param>
        /// <returns>정상 여부</returns>
        Task<bool> IsHealthyAsync(int maxUsagePercentage = 90, int minActiveCount = 1);

        /// <summary>
        /// 마지막 수집 시간 반환
        /// </summary>
        /// <returns>마지막 수집 시간</returns>
        DateTime GetLastCollectedTime();
    }
}
