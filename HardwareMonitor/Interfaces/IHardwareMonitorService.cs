using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HardwareMonitor.Models;
using HardwareMonitor.Models.HardwareModels;

namespace HardwareMonitor.Interfaces
{
    /// <summary>
    /// 통합 하드웨어 정보 제공 인터페이스
    /// </summary>
    public interface IHardwareMonitorService : IDisposable
    {
        /// <summary>
        /// 전체 하드웨어 정보를 수집하여 반환
        /// </summary>
        /// <returns>종합 하드웨어 정보</returns>
        Task<HardwareInfo> GetCompleteHardwareInfoAsync();

        /// <summary>
        /// CPU 사용률 정보 제공자 반환
        /// </summary>
        /// <returns>CPU 정보 제공자</returns>
        IHardwareInfoProvider<CPUInfo> GetCpuProvider();

        /// <summary>
        /// 메모리 사용률 정보 제공자 반환
        /// </summary>
        /// <returns>메모리 정보 제공자</returns>
        IHardwareInfoProvider<MemoryInfo> GetMemoryProvider();

        /// <summary>
        /// 디스크 사용률 정보 제공자 반환
        /// </summary>
        /// <returns>디스크 정보 제공자</returns>
        IHardwareInfoProvider<List<DiskInfo>> GetDiskProvider();

        /// <summary>
        /// 네트워크 인터페이스 정보 제공자 반환
        /// </summary>
        /// <returns>네트워크 정보 제공자</returns>
        IHardwareInfoProvider<NetworkInterfaceInfo> GetNetworkProvider();

        /// <summary>
        /// 시스템 상태 정보 제공자 반환
        /// </summary>
        /// <returns>시스템 정보 제공자</returns>
        IHardwareInfoProvider<SystemStatusInfo> GetSystemProvider();
    }
}
