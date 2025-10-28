using HardwareMonitor.Services.HardwareServices;
using Xunit.Abstractions;

namespace HardwareMonitorTest.HardwareUnitTest;

public class CpuTest
{
    private readonly ITestOutputHelper _output;

    public CpuTest(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public async Task GetCpuInfo_ShouldReturnValidData()
    {
        // Arrange
        var cpuProvider = new CpuInfoProvider();

        // Act
        var cpuInfo = await cpuProvider.GetInfoAsync();

        // Assert
        Assert.NotNull(cpuInfo);
        Assert.False(string.IsNullOrEmpty(cpuInfo.ProcessorName));
        Assert.True(cpuInfo.PhysicalCores > 0);
        Assert.True(cpuInfo.LogicalCores > 0);
        Assert.True(cpuInfo.LogicalCores >= cpuInfo.PhysicalCores);
        Assert.InRange(cpuInfo.UsagePercentage, 0, 100);
        Assert.InRange(cpuInfo.AverageUsagePercentage, 0, 100);

        // Output
        _output.WriteLine("=== CPU 정보 ===");
        _output.WriteLine($"프로세서 이름: {cpuInfo.ProcessorName}");
        _output.WriteLine($"물리 코어: {cpuInfo.PhysicalCores}");
        _output.WriteLine($"논리 코어: {cpuInfo.LogicalCores}");
        _output.WriteLine($"현재 사용률: {cpuInfo.UsagePercentage:F2}%");
        _output.WriteLine($"평균 사용률: {cpuInfo.AverageUsagePercentage:F2}%");
    }

    [Fact]
    public async Task GetCpuInfo_MultipleCalls_ShouldReturnConsistentCoreCount()
    {
        // Arrange
        var cpuProvider = new CpuInfoProvider();

        // Act
        var cpuInfo1 = await cpuProvider.GetInfoAsync();
        await Task.Delay(1000); // 1초 대기
        var cpuInfo2 = await cpuProvider.GetInfoAsync();

        // Assert
        Assert.Equal(cpuInfo1.ProcessorName, cpuInfo2.ProcessorName);
        Assert.Equal(cpuInfo1.PhysicalCores, cpuInfo2.PhysicalCores);
        Assert.Equal(cpuInfo1.LogicalCores, cpuInfo2.LogicalCores);

        _output.WriteLine("=== CPU 정보 일관성 테스트 ===");
        _output.WriteLine($"첫 번째 호출 - 사용률: {cpuInfo1.UsagePercentage:F2}%");
        _output.WriteLine($"두 번째 호출 - 사용률: {cpuInfo2.UsagePercentage:F2}%");
    }
}