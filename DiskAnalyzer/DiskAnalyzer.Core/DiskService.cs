namespace DiskAnalyzer.Core;

public class DiskService
{
    public List<DiskInfo> GetDisks()
    {
        List<DiskInfo> disks = new();

        foreach (DriveInfo drive in DriveInfo.GetDrives())
        {
            try
            {
                if (!drive.IsReady)
                    continue;

                DiskInfo disk = new DiskInfo
                {
                    Name = drive.Name,
                    TotalBytes = drive.TotalSize,
                    FreeBytes = drive.TotalFreeSpace
                };

                disks.Add(disk);
            }
            catch (Exception ex)
                when (ex is IOException || ex is UnauthorizedAccessException)
            {
                continue;
            }
        }

        return disks;
    }
}