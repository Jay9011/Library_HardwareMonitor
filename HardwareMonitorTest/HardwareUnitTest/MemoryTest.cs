using HardwareMonitor.Services.HardwareServices;
using Xunit.Abstractions;

namespace HardwareMonitorTest.HardwareUnitTest
{
    public class MemoryTest
    {
        private readonly ITestOutputHelper _output;

        public MemoryTest(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public async Task GetMemoryInfo_ShouldReturnValidData()
        {
            // Arrange
            var memoryProvider = new MemoryUsageInfoProvider();

            // Act
            var memoryInfo = await memoryProvider.GetInfoAsync();

            // Assert
            Assert.NotNull(memoryInfo);
            Assert.True(memoryInfo.TotalMemoryBytes > 0);
            Assert.True(memoryInfo.AvailableMemoryBytes >= 0);
            Assert.True(memoryInfo.UsedMemoryBytes >= 0);
            Assert.True(memoryInfo.AvailableMemoryBytes <= memoryInfo.TotalMemoryBytes);
            Assert.InRange(memoryInfo.UsagePercentage, 0, 100);

            // Output
            _output.WriteLine("=== 메모리 정보 ===");
            _output.WriteLine($"총 메모리: {memoryInfo.TotalMemoryFormatted}");
            _output.WriteLine($"사용 중: {memoryInfo.UsedMemoryFormatted}");
            _output.WriteLine($"사용 가능: {memoryInfo.AvailableMemoryFormatted}");
            _output.WriteLine($"사용률: {memoryInfo.UsagePercentage:F2}%");
        }

        [Fact]
        public async Task GetMemoryInfo_UsagePercentage_ShouldBeCalculatedCorrectly()
        {
            // Arrange
            var memoryProvider = new MemoryUsageInfoProvider();

            // Act
            var memoryInfo = await memoryProvider.GetInfoAsync();

            // Assert
            var expectedUsage = (double)memoryInfo.UsedMemoryBytes / memoryInfo.TotalMemoryBytes * 100;
            Assert.Equal(expectedUsage, memoryInfo.UsagePercentage, 2);

            _output.WriteLine("=== 메모리 사용률 계산 검증 ===");
            _output.WriteLine($"계산된 사용률: {expectedUsage:F2}%");
            _output.WriteLine($"실제 사용률: {memoryInfo.UsagePercentage:F2}%");
        }

        [Fact]
        public async Task GetMemoryInfo_FormattedStrings_ShouldNotBeEmpty()
        {
            // Arrange
            var memoryProvider = new MemoryUsageInfoProvider();

            // Act
            var memoryInfo = await memoryProvider.GetInfoAsync();

            // Assert
            Assert.False(string.IsNullOrEmpty(memoryInfo.TotalMemoryFormatted));
            Assert.False(string.IsNullOrEmpty(memoryInfo.UsedMemoryFormatted));
            Assert.False(string.IsNullOrEmpty(memoryInfo.AvailableMemoryFormatted));

            _output.WriteLine("=== 메모리 포맷팅 문자열 ===");
            _output.WriteLine($"TotalMemoryFormatted: {memoryInfo.TotalMemoryFormatted}");
            _output.WriteLine($"UsedMemoryFormatted: {memoryInfo.UsedMemoryFormatted}");
            _output.WriteLine($"AvailableMemoryFormatted: {memoryInfo.AvailableMemoryFormatted}");
        }
    }
}
