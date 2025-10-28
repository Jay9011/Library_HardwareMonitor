using HardwareMonitor.Models.HardwareModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace HardwareMonitor.Services.HardwareServices
{
    /// <summary>
    /// 네트워크 인터페이스 정보를 제공하는 클래스
    /// </summary>
    public class NetworkInterfaceInfoProvider : BaseHardwareInfoProvider<NetworkInterfaceInfo>
    {
        protected override Task<NetworkInterfaceInfo> CollectInfoAsync()
        {
            var networkInfo = new NetworkInterfaceInfo();

            try
            {
                // 호스트명 설정
                networkInfo.HostName = Environment.MachineName;

                // 네트워크 인터페이스 정보 수집
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
                var validMacAddresses = new List<string>();
                var activeIpAddresses = new List<string>();

                foreach (var nic in networkInterfaces)
                {
                    try
                    {
                        // 루프백과 터널 제외, 활성 상태인 어댑터만
                        if (nic.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                            nic.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
                            nic.OperationalStatus == OperationalStatus.Up)
                        {
                            // MAC 주소 수집
                            var macAddress = nic.GetPhysicalAddress().ToString();
                            if (!string.IsNullOrEmpty(macAddress) && macAddress != "000000000000")
                            {
                                validMacAddresses.Add(macAddress);
                            }

                            // IP 주소 수집
                            var ipProperties = nic.GetIPProperties();
                            foreach (var addr in ipProperties.UnicastAddresses)
                            {
                                if (addr.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                                {
                                    activeIpAddresses.Add(addr.Address.ToString());
                                }
                            }
                        }
                    }
                    catch
                    {
                        // 개별 어댑터 오류는 건너뛰고 계속 진행
                        continue;
                    }
                }

                networkInfo.AllMacAddresses = validMacAddresses.Distinct().OrderBy(x => x).ToList();
                networkInfo.PrimaryMacAddress = networkInfo.AllMacAddresses.FirstOrDefault() ?? string.Empty;
                networkInfo.ActiveIpAddresses = activeIpAddresses.Distinct().ToList();
            }
            catch
            {
                // 전체 조회 실패 시 기본값 유지 (빈 객체)
            }

            return Task.FromResult(networkInfo);
        }

        protected override bool ValidateHealth(NetworkInterfaceInfo info, int maxUsagePercentage = 90, int minActiveCount = 1)
        {
            return info != null &&
                   !string.IsNullOrEmpty(info.HostName) &&
                   !string.IsNullOrEmpty(info.PrimaryMacAddress) &&
                   info.AllMacAddresses.Count >= 1 &&
                   info.ActiveIpAddresses.Count >= minActiveCount;
        }
    }
}
