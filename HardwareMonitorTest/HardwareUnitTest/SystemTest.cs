using HardwareMonitor.Services.HardwareServices;
using Xunit.Abstractions;

namespace HardwareMonitorTest.HardwareUnitTest
{
    public class SystemTest
    {
        private readonly ITestOutputHelper _output;

        public SystemTest(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public async Task GetSystemInfo_ShouldReturnValidData()
        {
            // Arrange
            var systemProvider = new SystemStatusInfoProvider();

            // Act
            var systemInfo = await systemProvider.GetInfoAsync();

            // Assert
            Assert.NotNull(systemInfo);
            Assert.False(string.IsNullOrEmpty(systemInfo.ComputerName));
            Assert.False(string.IsNullOrEmpty(systemInfo.OperatingSystem));
            Assert.False(string.IsNullOrEmpty(systemInfo.Architecture));
            Assert.True(systemInfo.LastBootTime > DateTime.MinValue);
            Assert.True(systemInfo.LastBootTime <= DateTime.Now);
            Assert.True(systemInfo.Uptime.TotalSeconds > 0);

            // Output
            _output.WriteLine("=== 시스템 정보 ===");
            _output.WriteLine($"컴퓨터 이름: {systemInfo.ComputerName}");
            _output.WriteLine($"운영체제: {systemInfo.OperatingSystem}");
            _output.WriteLine($"아키텍처: {systemInfo.Architecture}");
            _output.WriteLine($"부팅 시간: {systemInfo.LastBootTime:yyyy-MM-dd HH:mm:ss}");
            _output.WriteLine($"가동 시간: {systemInfo.Uptime.Days}일 {systemInfo.Uptime.Hours}시간 {systemInfo.Uptime.Minutes}분 {systemInfo.Uptime.Seconds}초");
        }

        [Fact]
        public async Task GetSystemInfo_Uptime_ShouldBePositive()
        {
            // Arrange
            var systemProvider = new SystemStatusInfoProvider();

            // Act
            var systemInfo = await systemProvider.GetInfoAsync();

            // Assert
            Assert.True(systemInfo.Uptime.TotalMilliseconds > 0);
            Assert.True(systemInfo.Uptime.TotalSeconds > 0);
            Assert.True(systemInfo.Uptime.TotalMinutes > 0);

            _output.WriteLine("=== 시스템 가동 시간 ===");
            _output.WriteLine($"총 밀리초: {systemInfo.Uptime.TotalMilliseconds:N0}");
            _output.WriteLine($"총 초: {systemInfo.Uptime.TotalSeconds:N2}");
            _output.WriteLine($"총 분: {systemInfo.Uptime.TotalMinutes:N2}");
            _output.WriteLine($"총 시간: {systemInfo.Uptime.TotalHours:N2}");
            _output.WriteLine($"총 일: {systemInfo.Uptime.TotalDays:N2}");
        }

        [Fact]
        public async Task GetSystemInfo_LastBootTime_ShouldBeRealistic()
        {
            // Arrange
            var systemProvider = new SystemStatusInfoProvider();

            // Act
            var systemInfo = await systemProvider.GetInfoAsync();

            // Assert
            // 부팅 시간이 1년 이상 전이면 비현실적
            var oneYearAgo = DateTime.Now.AddYears(-1);
            Assert.True(systemInfo.LastBootTime > oneYearAgo,
                "부팅 시간이 너무 과거입니다. GetTickCount64 오버플로우 문제일 수 있습니다.");

            // 부팅 시간이 미래이면 안됨
            Assert.True(systemInfo.LastBootTime <= DateTime.Now,
                "부팅 시간이 미래입니다.");

            _output.WriteLine("=== 부팅 시간 검증 ===");
            _output.WriteLine($"현재 시간: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            _output.WriteLine($"부팅 시간: {systemInfo.LastBootTime:yyyy-MM-dd HH:mm:ss}");
            _output.WriteLine($"가동 시간: {systemInfo.Uptime}");
        }

        [Fact]
        public async Task GetSystemInfo_MultipleCalls_ShouldReturnConsistentData()
        {
            // Arrange
            var systemProvider = new SystemStatusInfoProvider();

            // Act
            var systemInfo1 = await systemProvider.GetInfoAsync();
            await Task.Delay(1000); // 1초 대기
            var systemInfo2 = await systemProvider.GetInfoAsync();

            // Assert
            Assert.Equal(systemInfo1.ComputerName, systemInfo2.ComputerName);
            Assert.Equal(systemInfo1.OperatingSystem, systemInfo2.OperatingSystem);
            Assert.Equal(systemInfo1.Architecture, systemInfo2.Architecture);

            // 부팅 시간은 거의 동일해야 함 (최대 2초 차이 허용)
            var bootTimeDifference = Math.Abs((systemInfo1.LastBootTime - systemInfo2.LastBootTime).TotalSeconds);
            Assert.True(bootTimeDifference < 2, $"부팅 시간 차이가 너무 큽니다: {bootTimeDifference}초");

            _output.WriteLine("=== 시스템 정보 일관성 테스트 ===");
            _output.WriteLine($"첫 번째 호출 - 가동 시간: {systemInfo1.Uptime}");
            _output.WriteLine($"두 번째 호출 - 가동 시간: {systemInfo2.Uptime}");
            _output.WriteLine($"부팅 시간 차이: {bootTimeDifference:F3}초");
        }
    }
}
