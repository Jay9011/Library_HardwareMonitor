using HardwareMonitor.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace HardwareMonitor.Services
{
    /// <summary>
    /// 하드웨어 정보 제공자의 공통 기능을 구현하는 기반 클래스
    /// </summary>
    /// <typeparam name="T">하드웨어 정보 타입</typeparam>
    public abstract class BaseHardwareInfoProvider<T> : IHardwareInfoProvider<T> where T : class
    {
        /// <summary>
        /// 캐시 데이터를 원자적으로 관리하기 위한 내부 클래스
        /// </summary>
        protected class CacheEntry
        {
            public T Data { get; }
            public DateTime CollectedTime { get; }

            public CacheEntry(T data, DateTime collectedTime)
            {
                Data = data;
                CollectedTime = collectedTime;
            }
        }

        private volatile CacheEntry _cache = null;
        private readonly SemaphoreSlim _cacheLock = new SemaphoreSlim(1, 1);
        protected readonly TimeSpan _cacheTimeout = TimeSpan.FromSeconds(5); // 5초 캐시
        protected bool _disposed = false;

        /// <summary>
        /// 하드웨어 정보를 실제로 수집하는 추상 메서드
        /// </summary>
        /// <returns>수집된 하드웨어 정보</returns>
        protected abstract Task<T> CollectInfoAsync();

        /// <summary>
        /// 하드웨어 상태 검사를 수행하는 가상 메서드
        /// </summary>
        /// <param name="info">검사할 하드웨어 정보</param>
        /// <param name="maxUsagePercentage">최대 사용률 임계값</param>
        /// <param name="minActiveCount">최소 활성 개수 임계값</param>
        /// <returns>정상 여부</returns>
        protected virtual bool ValidateHealth(T info, int maxUsagePercentage = 90, int minActiveCount = 1)
        {
            return info != null;
        }

        public async Task<T> GetInfoAsync()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(GetType().Name);
            }

            var currentCache = _cache;

            // 캐시가 유효한지 확인 (lock 없이 빠른 경로)
            if (currentCache != null && DateTime.Now - currentCache.CollectedTime < _cacheTimeout)
            {
                return currentCache.Data;
            }

            // 캐시 갱신이 필요한 경우 (lock 사용)
            await _cacheLock.WaitAsync().ConfigureAwait(false);
            try
            {
                // Double-checked locking
                currentCache = _cache;
                if (currentCache != null && DateTime.Now - currentCache.CollectedTime < _cacheTimeout)
                {
                    return currentCache.Data;
                }

                // 새로운 정보 수집
                var info = await CollectInfoAsync().ConfigureAwait(false);

                // 원자적으로 캐시 업데이트
                _cache = new CacheEntry(info, DateTime.Now);

                return info;
            }
            catch (Exception)
            {
                // 오류 발생 시 캐시된 정보가 있으면 반환, 없으면 기본 인스턴스 반환
                return currentCache?.Data ?? Activator.CreateInstance<T>();
            }
            finally
            {
                _cacheLock.Release();
            }
        }

        public virtual async Task<bool> IsHealthyAsync(int maxUsagePercentage = 90, int minActiveCount = 1)
        {
            try
            {
                var currentCache = _cache;
                T info;

                // 캐시가 있으면 사용, 없으면 새로 수집
                if (currentCache != null)
                {
                    info = currentCache.Data;
                }
                else
                {
                    info = await GetInfoAsync().ConfigureAwait(false);
                }

                return ValidateHealth(info, maxUsagePercentage, minActiveCount);
            }
            catch
            {
                return false;
            }
        }

        public DateTime GetLastCollectedTime()
        {
            var currentCache = _cache;
            return currentCache?.CollectedTime ?? DateTime.MinValue;
        }

        /// <summary>
        /// 관리되지 않는 리소스를 해제하기 위한 Dispose 패턴
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 해제할지 여부</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // 관리되는 리소스 정리
                    _cacheLock?.Dispose();
                    _cache = null;
                }
                // 비관리 리소스 정리는 하위 클래스에서 구현
                _disposed = true;
            }
        }

        /// <summary>
        /// IDisposable 구현
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
