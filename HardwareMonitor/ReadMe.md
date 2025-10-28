# HardwareMonitor

.NET Standard 2.0 기반의 하드웨어 모니터링 및 저장 용량 포맷팅 유틸리티 라이브러리입니다.

## 목차

- [유틸리티 기능](#유틸리티-기능)
  - [StorageFormatUtils](#storageformatutils)
  - [StorageExtensions](#storageextensions)
  - [사용 예제](#유틸리티-사용-예제)
- [하드웨어 모니터링](#하드웨어-모니터링)
  - [주요 기능](#주요-기능)
  - [모니터링 정보](#모니터링-정보)
  - [사용 예제](#하드웨어-모니터링-사용-예제)
- [요구사항](#요구사항)

---

## 유틸리티 기능

### StorageFormatUtils

바이트 단위의 저장 용량을 사람이 읽기 쉬운 형태로 변환하는 유틸리티 클래스입니다.

#### 지원 단위

- **Binary (1024 기반)**: KB, MB, GB, TB, PB
- **Decimal (1000 기반)**: kB, MB, GB, TB
- **IEC 표준**: KiB, MiB, GiB, TiB

#### 주요 메서드

##### 1. 기본 포맷팅

```csharp
// 자동 단위 선택
string formatted = StorageFormatUtils.FormatBytes(1536);
// 출력: "1.50 KB"

// 특정 단위 강제 지정
string formatted = StorageFormatUtils.FormatBytes(1048576, UnitType.MB, decimalPlaces: 2);
// 출력: "1.00 MB"

// 상세 옵션 사용
var options = new StorageFormatOptions
{
    DecimalPlaces = 3,
    AddSpaceBetweenValueAndUnit = false,
    ShowBytesForSmallValues = true,
    ZeroBytesText = "Empty"
};
string formatted = StorageFormatUtils.FormatBytes(2048, options);
// 출력: "2.000KB"
```

##### 2. 단위 변환

```csharp
// 단위별 용량을 바이트로 변환
long bytes = StorageFormatUtils.ConvertToBytes(1.5, UnitType.GB);
// 결과: 1610612736

// 바이트를 특정 단위로 정규화
double normalized = StorageFormatUtils.NormalizeToUnit(1073741824, UnitType.GB);
// 결과: 1.0
```

##### 3. 사용률 포맷팅

```csharp
// 사용량/전체 형식
string ratio = StorageFormatUtils.FormatUsageRatio(536870912, 1073741824);
// 출력: "512.00 MB / 1.00 GB"

// 퍼센테이지 포함
string usage = StorageFormatUtils.FormatUsageWithPercentage(536870912, 1073741824);
// 출력: "512.00 MB (50.0%)"
```

#### StorageFormatOptions 상세

| 속성 | 타입 | 기본값 | 설명 |
|------|------|--------|------|
| `DecimalPlaces` | int | 2 | 소수점 자릿수 |
| `AddSpaceBetweenValueAndUnit` | bool | true | 숫자와 단위 사이 공백 추가 여부 |
| `ZeroBytesText` | string | "0 B" | 0 바이트일 때 표시할 문자열 |
| `ShowBytesForSmallValues` | bool | true | 1024 미만일 때 바이트 단위 표시 여부 |
| `ForceUnit` | UnitType? | null | 강제로 사용할 특정 단위 (null이면 자동 선택) |

---

### StorageExtensions

`long` 타입에 대한 확장 메서드로 간편하게 용량 문자열을 생성할 수 있습니다.

#### 주요 확장 메서드

##### 1. 자동 단위 선택

```csharp
long bytes = 1073741824;
string formatted = bytes.ToStorageString();
// 출력: "1.00 GB"

// 소수점 자릿수 지정
string formatted = bytes.ToStorageString(decimalPlaces: 3);
// 출력: "1.000 GB"

// 상세 옵션 사용
var options = new StorageFormatOptions { DecimalPlaces = 1 };
string formatted = bytes.ToStorageString(options);
// 출력: "1.0 GB"
```

##### 2. 특정 단위 강제 지정

```csharp
long bytes = 1536;

// Binary 단위 (1024 기반)
bytes.ToKB();    // "1.50 KB"
bytes.ToMB();    // "0.00 MB"
bytes.ToGB();    // "0.00 GB"
bytes.ToTB();    // "0.00 TB"

// IEC 표준 (1024 기반)
bytes.ToKiB();   // "1.50 KiB"
bytes.ToMiB();   // "0.00 MiB"
bytes.ToGiB();   // "0.00 GiB"
bytes.ToTiB();   // "0.00 TiB"

// UnitType enum 사용
bytes.ToStorageString(UnitType.MB, decimalPlaces: 3);
// 출력: "0.001 MB"
```

##### 3. 사용률 표시

```csharp
long used = 8589934592;    // 8 GB
long total = 17179869184;  // 16 GB

// 퍼센테이지 포함
string usage = used.ToUsageString(total);
// 출력: "8.00 GB (50.0%)"

// 옵션 지정
var options = new StorageFormatOptions { DecimalPlaces = 1 };
string usage = used.ToUsageString(total, options);
// 출력: "8.0 GB (50.0%)"
```

---

### 유틸리티 사용 예제

#### 예제 1: 파일 크기 표시

```csharp
using HardwareMonitor.Utils;

long fileSize = 2147483648; // 2 GB

// 자동 단위 선택
Console.WriteLine($"파일 크기: {fileSize.ToStorageString()}");
// 출력: "파일 크기: 2.00 GB"

// MB로 강제 표시
Console.WriteLine($"파일 크기: {fileSize.ToMB()} megabytes");
// 출력: "파일 크기: 2048.00 MB megabytes"
```

#### 예제 2: 디스크 사용률 표시

```csharp
using HardwareMonitor.Utils;

long totalDisk = 500L * 1024 * 1024 * 1024;  // 500 GB
long usedDisk = 350L * 1024 * 1024 * 1024;   // 350 GB

// 사용량/전체 형식
string ratio = StorageFormatUtils.FormatUsageRatio(usedDisk, totalDisk);
Console.WriteLine($"디스크 사용: {ratio}");
// 출력: "디스크 사용: 350.00 GB / 500.00 GB"

// 퍼센테이지 포함
string usage = usedDisk.ToUsageString(totalDisk);
Console.WriteLine($"디스크 사용: {usage}");
// 출력: "디스크 사용: 350.00 GB (70.0%)"
```

#### 예제 3: 단위 변환

```csharp
using HardwareMonitor.Utils;

// GB를 바이트로 변환
long bytes = StorageFormatUtils.ConvertToBytes(2.5, UnitType.GB);
Console.WriteLine($"2.5 GB = {bytes} bytes");
// 출력: "2.5 GB = 2684354560 bytes"

// 바이트를 GB로 정규화
double gb = StorageFormatUtils.NormalizeToUnit(2684354560, UnitType.GB);
Console.WriteLine($"2684354560 bytes = {gb} GB");
// 출력: "2684354560 bytes = 2.5 GB"
```

#### 예제 4: 커스텀 포맷 옵션

```csharp
using HardwareMonitor.Utils;

var options = new StorageFormatOptions
{
    DecimalPlaces = 3,
    AddSpaceBetweenValueAndUnit = false,
    ShowBytesForSmallValues = false,
    ForceUnit = UnitType.MiB
};

long bytes = 1048576; // 1 MiB
string formatted = bytes.ToStorageString(options);
Console.WriteLine(formatted);
// 출력: "1.000MiB"
```

---

## 하드웨어 모니터링

`HardwareMonitorService`는 시스템의 다양한 하드웨어 정보를 실시간으로 수집하고 모니터링할 수 있는 통합 서비스입니다.

### 주요 기능

- **CPU 모니터링**: 프로세서 정보, 사용률, 코어 수
- **메모리 모니터링**: 전체/사용/가용 메모리 정보
- **디스크 모니터링**: 드라이브별 용량 및 사용률
- **네트워크 모니터링**: MAC 주소, IP 주소, 호스트명
- **시스템 정보**: OS, 아키텍처, 부팅 시간, 가동 시간

### 모니터링 정보

#### 1. CPU 정보 (CPUInfo)

```csharp
public class CPUInfo
{
    public string ProcessorName { get; set; }           // 프로세서 이름
    public int PhysicalCores { get; set; }              // 물리 코어 수
    public int LogicalCores { get; set; }               // 논리 코어 수
    public double UsagePercentage { get; set; }         // 현재 CPU 사용률
    public double AverageUsagePercentage { get; set; }  // 평균 CPU 사용률
}
```

#### 2. 메모리 정보 (MemoryInfo)

```csharp
public class MemoryInfo
{
    public long TotalMemoryBytes { get; set; }          // 총 메모리 용량
    public long AvailableMemoryBytes { get; set; }      // 사용 가능한 메모리
    public long UsedMemoryBytes { get; }                // 사용 중인 메모리
    public string TotalMemoryFormatted { get; }         // 포맷된 총 메모리
    public string UsedMemoryFormatted { get; }          // 포맷된 사용 메모리
    public string AvailableMemoryFormatted { get; }     // 포맷된 가용 메모리
    public double UsagePercentage { get; }              // 메모리 사용률
}
```

#### 3. 디스크 정보 (DiskInfo)

```csharp
public class DiskInfo
{
    public string DriveName { get; set; }        // 드라이브명
    public long TotalSizeBytes { get; set; }     // 총 용량
    public long FreeSizeBytes { get; set; }      // 사용 가능한 용량
    public long UsedSizeBytes { get; }           // 사용 중인 용량
    public string TotalSizeFormatted { get; }    // 포맷된 총 용량
    public string UsedSizeFormatted { get; }     // 포맷된 사용 용량
    public string FreeSizeFormatted { get; }     // 포맷된 가용 용량
    public double UsagePercentage { get; }       // 디스크 사용률
}
```

#### 4. 네트워크 정보 (NetworkInterfaceInfo)

```csharp
public class NetworkInterfaceInfo
{
    public string PrimaryMacAddress { get; set; }         // 주요 MAC 주소
    public List<string> AllMacAddresses { get; set; }     // 모든 MAC 주소
    public List<string> ActiveIpAddresses { get; set; }   // 활성 IP 주소
    public string HostName { get; set; }                  // 호스트 이름
}
```

#### 5. 시스템 정보 (SystemStatusInfo)

```csharp
public class SystemStatusInfo
{
    public string ComputerName { get; set; }      // 컴퓨터명
    public string OperatingSystem { get; set; }   // 운영체제
    public string Architecture { get; set; }      // 아키텍처
    public DateTime LastBootTime { get; set; }    // 부팅 시간
    public TimeSpan Uptime { get; }               // 가동 시간
}
```

#### 6. 통합 하드웨어 정보 (HardwareInfo)

```csharp
public class HardwareInfo
{
    public CPUInfo CPUUsage { get; set; }
    public MemoryInfo MemoryUsage { get; set; }
    public List<DiskInfo> DiskUsages { get; set; }
    public NetworkInterfaceInfo NetworkInterface { get; set; }
    public SystemStatusInfo SystemStatus { get; set; }
    public DateTime CollectedAt { get; set; }
}
```

---

### 하드웨어 모니터링 사용 예제

#### 예제 1: 전체 하드웨어 정보 수집

```csharp
using HardwareMonitor;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using (var monitor = new HardwareMonitorService())
        {
            // 모든 하드웨어 정보를 한 번에 수집 (병렬 처리)
            var hwInfo = await monitor.GetCompleteHardwareInfoAsync();
            
            Console.WriteLine($"수집 시간: {hwInfo.CollectedAt}");
            Console.WriteLine($"컴퓨터명: {hwInfo.SystemStatus.ComputerName}");
            Console.WriteLine($"운영체제: {hwInfo.SystemStatus.OperatingSystem}");
            Console.WriteLine($"CPU: {hwInfo.CPUUsage.ProcessorName}");
            Console.WriteLine($"CPU 사용률: {hwInfo.CPUUsage.UsagePercentage:F2}%");
            Console.WriteLine($"메모리 사용: {hwInfo.MemoryUsage.UsedMemoryFormatted} / {hwInfo.MemoryUsage.TotalMemoryFormatted}");
            
            foreach (var disk in hwInfo.DiskUsages)
            {
                Console.WriteLine($"디스크 {disk.DriveName}: {disk.UsedSizeFormatted} / {disk.TotalSizeFormatted} ({disk.UsagePercentage:F1}%)");
            }
        }
    }
}
```

#### 예제 2: 개별 하드웨어 정보 수집

```csharp
using HardwareMonitor;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using (var monitor = new HardwareMonitorService())
        {
            // CPU 정보만 수집
            var cpuProvider = monitor.GetCpuProvider();
            var cpuInfo = await cpuProvider.GetInfoAsync();
            
            Console.WriteLine($"프로세서: {cpuInfo.ProcessorName}");
            Console.WriteLine($"물리 코어: {cpuInfo.PhysicalCores}");
            Console.WriteLine($"논리 코어: {cpuInfo.LogicalCores}");
            Console.WriteLine($"현재 사용률: {cpuInfo.UsagePercentage:F2}%");
            
            // 메모리 정보만 수집
            var memoryProvider = monitor.GetMemoryProvider();
            var memoryInfo = await memoryProvider.GetInfoAsync();
            
            Console.WriteLine($"\n메모리 정보:");
            Console.WriteLine($"총 용량: {memoryInfo.TotalMemoryFormatted}");
            Console.WriteLine($"사용 중: {memoryInfo.UsedMemoryFormatted}");
            Console.WriteLine($"사용 가능: {memoryInfo.AvailableMemoryFormatted}");
            Console.WriteLine($"사용률: {memoryInfo.UsagePercentage:F2}%");
        }
    }
}
```

#### 예제 3: 실시간 모니터링

```csharp
using HardwareMonitor;
using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using (var monitor = new HardwareMonitorService())
        {
            var cpuProvider = monitor.GetCpuProvider();
            var memoryProvider = monitor.GetMemoryProvider();
            
            // 10초 동안 1초마다 모니터링
            for (int i = 0; i < 10; i++)
            {
                var cpuInfo = await cpuProvider.GetInfoAsync();
                var memoryInfo = await memoryProvider.GetInfoAsync();
                
                Console.Clear();
                Console.WriteLine($"=== 하드웨어 모니터링 ({i + 1}/10) ===");
                Console.WriteLine($"CPU 사용률: {cpuInfo.UsagePercentage:F2}%");
                Console.WriteLine($"메모리 사용률: {memoryInfo.UsagePercentage:F2}%");
                Console.WriteLine($"사용 메모리: {memoryInfo.UsedMemoryFormatted} / {memoryInfo.TotalMemoryFormatted}");
                
                await Task.Delay(1000);
            }
        }
    }
}
```

#### 예제 4: 디스크 및 네트워크 정보

```csharp
using HardwareMonitor;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using (var monitor = new HardwareMonitorService())
        {
            // 디스크 정보
            var diskProvider = monitor.GetDiskProvider();
            var diskInfos = await diskProvider.GetInfoAsync();
            
            Console.WriteLine("=== 디스크 정보 ===");
            foreach (var disk in diskInfos)
            {
                Console.WriteLine($"\n드라이브: {disk.DriveName}");
                Console.WriteLine($"총 용량: {disk.TotalSizeFormatted}");
                Console.WriteLine($"사용 중: {disk.UsedSizeFormatted}");
                Console.WriteLine($"여유 공간: {disk.FreeSizeFormatted}");
                Console.WriteLine($"사용률: {disk.UsagePercentage:F2}%");
            }
            
            // 네트워크 정보
            var networkProvider = monitor.GetNetworkProvider();
            var networkInfo = await networkProvider.GetInfoAsync();
            
            Console.WriteLine("\n=== 네트워크 정보 ===");
            Console.WriteLine($"호스트명: {networkInfo.HostName}");
            Console.WriteLine($"주요 MAC: {networkInfo.PrimaryMacAddress}");
            Console.WriteLine($"IP 주소:");
            foreach (var ip in networkInfo.ActiveIpAddresses)
            {
                Console.WriteLine($"  - {ip}");
            }
        }
    }
}
```

#### 예제 5: 시스템 정보 및 가동 시간

```csharp
using HardwareMonitor;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using (var monitor = new HardwareMonitorService())
        {
            var systemProvider = monitor.GetSystemProvider();
            var systemInfo = await systemProvider.GetInfoAsync();
            
            Console.WriteLine("=== 시스템 정보 ===");
            Console.WriteLine($"컴퓨터명: {systemInfo.ComputerName}");
            Console.WriteLine($"운영체제: {systemInfo.OperatingSystem}");
            Console.WriteLine($"아키텍처: {systemInfo.Architecture}");
            Console.WriteLine($"마지막 부팅: {systemInfo.LastBootTime}");
            Console.WriteLine($"가동 시간: {systemInfo.Uptime.Days}일 {systemInfo.Uptime.Hours}시간 {systemInfo.Uptime.Minutes}분");
        }
    }
}
```

---

## 요구사항

- **.NET Standard 2.0** 이상
- **의존성 패키지**:
  - `System.Diagnostics.PerformanceCounter` (v9.0.10)
  - `System.Management` (v9.0.10)
