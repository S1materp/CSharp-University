namespace DiskAnalyzer.Core;

public static class ScanStatistics
{
    public static List<FileItem> GetLargestFiles(
        ScanResult result,
        int count = 10)
    {
        return result.Files
            .OrderByDescending(file => file.SizeBytes)
            .Take(count)
            .ToList();
    }

    public static List<FolderItem> GetLargestFolders(
        ScanResult result,
        int count = 10)
    {
        return result.Folders
            .OrderByDescending(folder => folder.SizeBytes)
            .Take(count)
            .ToList();
    }

    public static List<ExtensionInfo> GetExtensions(ScanResult result)
    {
        return result.Files
            .GroupBy(file => string.IsNullOrEmpty(file.Extension)
                ? "(без расширения)"
                : file.Extension)
            .Select(group => new ExtensionInfo
            {
                Extension = group.Key,
                FileCount = group.Count(),
                SizeBytes = group.Sum(file => file.SizeBytes)
            })
            .OrderByDescending(info => info.SizeBytes)
            .ToList();
    }
}