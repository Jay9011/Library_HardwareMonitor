using HardwareMonitor.Models.HardwareModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HardwareMonitor.Services.HardwareServices
{
    /// <summary>
    /// 디스크 사용률 정보를 제공하는 클래스
    /// </summary>
    public class DiskInfoProvider : BaseHardwareInfoProvider<List<DiskInfo>>
    {
        protected override Task<List<DiskInfo>> CollectInfoAsync()
        {
            var diskInfos = new List<DiskInfo>();

            try
            {
                var drives = DriveInfo.GetDrives();

                foreach (var drive in drives)
                {
                    try
                    {
                        // Fixed 드라이브만 모니터링 (네트워크 드라이브, USB 등 제외)
                        if (drive.DriveType == DriveType.Fixed && drive.IsReady)
                        {
                            diskInfos.Add(new DiskInfo
                            {
                                DriveName = drive.Name,
                                TotalSizeBytes = drive.TotalSize,
                                FreeSizeBytes = drive.AvailableFreeSpace
                            });
                        }
                    }
                    catch
                    {
                        // 개별 드라이브 오류는 건너뛰고 계속 진행
                        continue;
                    }
                }
            }
            catch
            {
                // 전체 조회 실패 시 빈 리스트 반환
            }

            return Task.FromResult(diskInfos);
        }

        protected override bool ValidateHealth(List<DiskInfo> info, int maxUsagePercentage = 90, int minActiveCount = 1)
        {
            if (info == null || info.Count < minActiveCount)
                return false;

            // 모든 디스크가 임계값 미만 사용 중인지 확인
            return info.All(disk => disk.UsagePercentage < maxUsagePercentage);
        }
    }
}
