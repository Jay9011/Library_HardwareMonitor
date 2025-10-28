using HardwareMonitor.Services.HardwareServices;
using Xunit.Abstractions;

namespace HardwareMonitorTest.HardwareUnitTest
{
    public class DiskTest
    {
        private readonly ITestOutputHelper _output;

        public DiskTest(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public async Task GetDiskInfo_ShouldReturnValidData()
        {
            // Arrange
            var diskProvider = new DiskInfoProvider();

            // Act
            var diskInfoList = await diskProvider.GetInfoAsync();

            // Assert
            Assert.NotNull(diskInfoList);
            Assert.NotEmpty(diskInfoList);

            foreach (var disk in diskInfoList)
            {
                Assert.False(string.IsNullOrEmpty(disk.DriveName));
                Assert.True(disk.TotalSizeBytes > 0);
                Assert.True(disk.FreeSizeBytes >= 0);
                Assert.True(disk.UsedSizeBytes >= 0);
                Assert.True(disk.FreeSizeBytes <= disk.TotalSizeBytes);
                Assert.InRange(disk.UsagePercentage, 0, 100);
            }

            // Output
            _output.WriteLine("=== 디스크 정보 ===");
            foreach (var disk in diskInfoList)
            {
                _output.WriteLine($"\n드라이브: {disk.DriveName}");
                _output.WriteLine($"  총 용량: {disk.TotalSizeFormatted}");
                _output.WriteLine($"  사용 중: {disk.UsedSizeFormatted}");
                _output.WriteLine($"  여유 공간: {disk.FreeSizeFormatted}");
                _output.WriteLine($"  사용률: {disk.UsagePercentage:F2}%");
            }
        }

        [Fact]
        public async Task GetDiskInfo_AllDrives_ShouldHaveValidNames()
        {
            // Arrange
            var diskProvider = new DiskInfoProvider();

            // Act
            var diskInfoList = await diskProvider.GetInfoAsync();

            // Assert
            Assert.All(diskInfoList, disk =>
            {
                Assert.False(string.IsNullOrWhiteSpace(disk.DriveName));
                Assert.Matches(@"^[A-Z]:\\?$", disk.DriveName); // Windows 드라이브 형식 검증
            });

            _output.WriteLine("=== 디스크 드라이브 이름 목록 ===");
            foreach (var disk in diskInfoList)
            {
                _output.WriteLine($"드라이브: {disk.DriveName}");
            }
        }

        [Fact]
        public async Task GetDiskInfo_UsagePercentage_ShouldBeCalculatedCorrectly()
        {
            // Arrange
            var diskProvider = new DiskInfoProvider();

            // Act
            var diskInfoList = await diskProvider.GetInfoAsync();

            // Assert
            foreach (var disk in diskInfoList)
            {
                var expectedUsage = (double)disk.UsedSizeBytes / disk.TotalSizeBytes * 100;
                Assert.Equal(expectedUsage, disk.UsagePercentage, 2);
            }

            _output.WriteLine("=== 디스크 사용률 계산 검증 ===");
            foreach (var disk in diskInfoList)
            {
                _output.WriteLine($"{disk.DriveName} 사용률: {disk.UsagePercentage:F2}%");
            }
        }
    }
}
