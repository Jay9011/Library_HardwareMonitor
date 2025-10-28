using HardwareMonitor;
using Xunit.Abstractions;

namespace HardwareMonitorTest
{
    public class TotalHardwareInfoTest
    {
        private readonly ITestOutputHelper _output;

        public TotalHardwareInfoTest(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public async Task GetCompleteHardwareInfo_ShouldReturnAllComponents()
        {
            // Arrange
            var service = new HardwareMonitorService();

            // Act
            var hardwareInfo = await service.GetCompleteHardwareInfoAsync();

            // Assert
            Assert.NotNull(hardwareInfo);
            Assert.NotNull(hardwareInfo.CPUUsage);
            Assert.NotNull(hardwareInfo.MemoryUsage);
            Assert.NotNull(hardwareInfo.DiskUsages);
            Assert.NotNull(hardwareInfo.NetworkInterface);
            Assert.NotNull(hardwareInfo.SystemStatus);
            Assert.True(hardwareInfo.CollectedAt <= DateTime.UtcNow);

            // Output
            _output.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            _output.WriteLine("║            전체 하드웨어 정보 통합 테스트                      ║");
            _output.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            _output.WriteLine($"\n수집 시간: {hardwareInfo.CollectedAt:yyyy-MM-dd HH:mm:ss} UTC\n");

            // CPU 정보
            _output.WriteLine("┌─── CPU 정보 ─────────────────────────────────────────────┐");
            _output.WriteLine($"│ 프로세서: {hardwareInfo.CPUUsage.ProcessorName}");
            _output.WriteLine($"│ 물리 코어: {hardwareInfo.CPUUsage.PhysicalCores} / 논리 코어: {hardwareInfo.CPUUsage.LogicalCores}");
            _output.WriteLine($"│ 사용률: {hardwareInfo.CPUUsage.UsagePercentage:F2}% (평균: {hardwareInfo.CPUUsage.AverageUsagePercentage:F2}%)");
            _output.WriteLine("└────────────────────────────────────────────────────────────┘\n");

            // 메모리 정보
            _output.WriteLine("┌─── 메모리 정보 ──────────────────────────────────────────┐");
            _output.WriteLine($"│ 총 메모리: {hardwareInfo.MemoryUsage.TotalMemoryFormatted}");
            _output.WriteLine($"│ 사용 중: {hardwareInfo.MemoryUsage.UsedMemoryFormatted} ({hardwareInfo.MemoryUsage.UsagePercentage:F2}%)");
            _output.WriteLine($"│ 사용 가능: {hardwareInfo.MemoryUsage.AvailableMemoryFormatted}");
            _output.WriteLine("└────────────────────────────────────────────────────────────┘\n");

            // 디스크 정보
            _output.WriteLine("┌─── 디스크 정보 ──────────────────────────────────────────┐");
            foreach (var disk in hardwareInfo.DiskUsages)
            {
                _output.WriteLine($"│ 드라이브: {disk.DriveName}");
                _output.WriteLine($"│   총 용량: {disk.TotalSizeFormatted}");
                _output.WriteLine($"│   사용 중: {disk.UsedSizeFormatted} ({disk.UsagePercentage:F2}%)");
                _output.WriteLine($"│   여유 공간: {disk.FreeSizeFormatted}");
                _output.WriteLine("│");
            }
            _output.WriteLine("└────────────────────────────────────────────────────────────┘\n");

            // 네트워크 정보
            _output.WriteLine("┌─── 네트워크 정보 ────────────────────────────────────────┐");
            _output.WriteLine($"│ 호스트 이름: {hardwareInfo.NetworkInterface.HostName}");
            _output.WriteLine($"│ 주요 MAC 주소: {hardwareInfo.NetworkInterface.PrimaryMacAddress}");
            _output.WriteLine($"│ MAC 주소 개수: {hardwareInfo.NetworkInterface.AllMacAddresses.Count}");
            _output.WriteLine($"│ 활성 IP 개수: {hardwareInfo.NetworkInterface.ActiveIpAddresses.Count}");
            _output.WriteLine("└────────────────────────────────────────────────────────────┘\n");

            // 시스템 정보
            _output.WriteLine("┌─── 시스템 정보 ──────────────────────────────────────────┐");
            _output.WriteLine($"│ 컴퓨터 이름: {hardwareInfo.SystemStatus.ComputerName}");
            _output.WriteLine($"│ 운영체제: {hardwareInfo.SystemStatus.OperatingSystem}");
            _output.WriteLine($"│ 아키텍처: {hardwareInfo.SystemStatus.Architecture}");
            _output.WriteLine($"│ 부팅 시간: {hardwareInfo.SystemStatus.LastBootTime:yyyy-MM-dd HH:mm:ss}");
            _output.WriteLine($"│ 가동 시간: {hardwareInfo.SystemStatus.Uptime.Days}일 {hardwareInfo.SystemStatus.Uptime.Hours}시간 {hardwareInfo.SystemStatus.Uptime.Minutes}분");
            _output.WriteLine("└────────────────────────────────────────────────────────────┘");
        }

        [Fact]
        public async Task GetCompleteHardwareInfo_CPU_ShouldBeValid()
        {
            // Arrange
            var service = new HardwareMonitorService();

            // Act
            var hardwareInfo = await service.GetCompleteHardwareInfoAsync();

            // Assert
            Assert.False(string.IsNullOrEmpty(hardwareInfo.CPUUsage.ProcessorName));
            Assert.True(hardwareInfo.CPUUsage.PhysicalCores > 0);
            Assert.True(hardwareInfo.CPUUsage.LogicalCores > 0);
            Assert.InRange(hardwareInfo.CPUUsage.UsagePercentage, 0, 100);

            _output.WriteLine("CPU 정보 검증 완료");
        }

        [Fact]
        public async Task GetCompleteHardwareInfo_Memory_ShouldBeValid()
        {
            // Arrange
            var service = new HardwareMonitorService();

            // Act
            var hardwareInfo = await service.GetCompleteHardwareInfoAsync();

            // Assert
            Assert.True(hardwareInfo.MemoryUsage.TotalMemoryBytes > 0);
            Assert.True(hardwareInfo.MemoryUsage.AvailableMemoryBytes >= 0);
            Assert.InRange(hardwareInfo.MemoryUsage.UsagePercentage, 0, 100);

            _output.WriteLine("메모리 정보 검증 완료");
        }

        [Fact]
        public async Task GetCompleteHardwareInfo_Disk_ShouldBeValid()
        {
            // Arrange
            var service = new HardwareMonitorService();

            // Act
            var hardwareInfo = await service.GetCompleteHardwareInfoAsync();

            // Assert
            Assert.NotEmpty(hardwareInfo.DiskUsages);
            Assert.All(hardwareInfo.DiskUsages, disk =>
            {
                Assert.False(string.IsNullOrEmpty(disk.DriveName));
                Assert.True(disk.TotalSizeBytes > 0);
                Assert.InRange(disk.UsagePercentage, 0, 100);
            });

            _output.WriteLine("디스크 정보 검증 완료");
        }

        [Fact]
        public async Task GetCompleteHardwareInfo_Network_ShouldBeValid()
        {
            // Arrange
            var service = new HardwareMonitorService();

            // Act
            var hardwareInfo = await service.GetCompleteHardwareInfoAsync();

            // Assert
            Assert.False(string.IsNullOrEmpty(hardwareInfo.NetworkInterface.HostName));
            Assert.NotNull(hardwareInfo.NetworkInterface.AllMacAddresses);
            Assert.NotNull(hardwareInfo.NetworkInterface.ActiveIpAddresses);

            _output.WriteLine("네트워크 정보 검증 완료");
        }

        [Fact]
        public async Task GetCompleteHardwareInfo_System_ShouldBeValid()
        {
            // Arrange
            var service = new HardwareMonitorService();

            // Act
            var hardwareInfo = await service.GetCompleteHardwareInfoAsync();

            // Assert
            Assert.False(string.IsNullOrEmpty(hardwareInfo.SystemStatus.ComputerName));
            Assert.False(string.IsNullOrEmpty(hardwareInfo.SystemStatus.OperatingSystem));
            Assert.True(hardwareInfo.SystemStatus.LastBootTime > DateTime.MinValue);
            Assert.True(hardwareInfo.SystemStatus.Uptime.TotalSeconds > 0);

            _output.WriteLine("시스템 정보 검증 완료");
        }

        [Fact]
        public async Task GetCompleteHardwareInfo_MultipleCalls_ShouldSucceed()
        {
            // Arrange
            var service = new HardwareMonitorService();

            // Act
            var info1 = await service.GetCompleteHardwareInfoAsync();
            await Task.Delay(1000);
            var info2 = await service.GetCompleteHardwareInfoAsync();

            // Assert
            Assert.NotNull(info1);
            Assert.NotNull(info2);
            Assert.True(info2.CollectedAt >= info1.CollectedAt);

            _output.WriteLine("=== 다중 호출 테스트 ===");
            _output.WriteLine($"첫 번째 수집: {info1.CollectedAt:HH:mm:ss.fff}");
            _output.WriteLine($"두 번째 수집: {info2.CollectedAt:HH:mm:ss.fff}");
        }
    }
}
