using HardwareMonitor.Services.HardwareServices;
using Xunit.Abstractions;

namespace HardwareMonitorTest.HardwareUnitTest
{
    public class NetworkTest
    {
        private readonly ITestOutputHelper _output;

        public NetworkTest(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public async Task GetNetworkInfo_ShouldReturnValidData()
        {
            // Arrange
            var networkProvider = new NetworkInterfaceInfoProvider();

            // Act
            var networkInfo = await networkProvider.GetInfoAsync();

            // Assert
            Assert.NotNull(networkInfo);
            Assert.False(string.IsNullOrEmpty(networkInfo.HostName));
            Assert.NotNull(networkInfo.AllMacAddresses);
            Assert.NotNull(networkInfo.ActiveIpAddresses);

            // Output
            _output.WriteLine("=== 네트워크 정보 ===");
            _output.WriteLine($"호스트 이름: {networkInfo.HostName}");
            _output.WriteLine($"주요 MAC 주소: {networkInfo.PrimaryMacAddress}");
            _output.WriteLine($"\nMAC 주소 목록:");
            foreach (var mac in networkInfo.AllMacAddresses)
            {
                _output.WriteLine($"  - {mac}");
            }
            _output.WriteLine($"\n활성 IP 주소 목록:");
            foreach (var ip in networkInfo.ActiveIpAddresses)
            {
                _output.WriteLine($"  - {ip}");
            }
        }

        [Fact]
        public async Task GetNetworkInfo_PrimaryMacAddress_ShouldBeInAllMacAddresses()
        {
            // Arrange
            var networkProvider = new NetworkInterfaceInfoProvider();

            // Act
            var networkInfo = await networkProvider.GetInfoAsync();

            // Assert
            if (!string.IsNullOrEmpty(networkInfo.PrimaryMacAddress))
            {
                Assert.Contains(networkInfo.PrimaryMacAddress, networkInfo.AllMacAddresses);
                _output.WriteLine($"주요 MAC 주소 '{networkInfo.PrimaryMacAddress}'가 전체 목록에 포함되어 있습니다.");
            }
            else
            {
                _output.WriteLine("주요 MAC 주소가 설정되지 않았습니다.");
            }
        }

        [Fact]
        public async Task GetNetworkInfo_MacAddresses_ShouldHaveValidFormat()
        {
            // Arrange
            var networkProvider = new NetworkInterfaceInfoProvider();

            // Act
            var networkInfo = await networkProvider.GetInfoAsync();

            // Assert
            foreach (var mac in networkInfo.AllMacAddresses)
            {
                // MAC 주소 형식 검증
                // 허용 형식: 00:11:22:33:44:55, 00-11-22-33-44-55, 001122334455
                Assert.Matches(@"^([0-9A-F]{2}[:-]){5}[0-9A-F]{2}$|^[0-9A-F]{12}$", mac.ToUpper());
            }

            _output.WriteLine("=== MAC 주소 형식 검증 완료 ===");
            _output.WriteLine($"검증된 MAC 주소 개수: {networkInfo.AllMacAddresses.Count}");
            foreach (var mac in networkInfo.AllMacAddresses)
            {
                _output.WriteLine($"  MAC: {mac}");
            }
        }

        [Fact]
        public async Task GetNetworkInfo_ActiveIpAddresses_ShouldNotBeEmpty()
        {
            // Arrange
            var networkProvider = new NetworkInterfaceInfoProvider();

            // Act
            var networkInfo = await networkProvider.GetInfoAsync();

            // Assert
            Assert.NotEmpty(networkInfo.ActiveIpAddresses);

            _output.WriteLine("=== 활성 IP 주소 ===");
            _output.WriteLine($"활성 IP 개수: {networkInfo.ActiveIpAddresses.Count}");
            foreach (var ip in networkInfo.ActiveIpAddresses)
            {
                _output.WriteLine($"  {ip}");
            }
        }
    }
}
