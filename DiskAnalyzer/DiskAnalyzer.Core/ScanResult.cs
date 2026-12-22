namespace DiskAnalyzer.Core;

public class ScanResult
{
    public string RootPath { get; set; } = string.Empty;

    public DateTime ScanTime { get; set; }

    public ScanMode Mode { get; set; }

    public List<FileItem> Files { get; set; } = new();

    public List<FolderItem> Folders { get; set; } = new();

    public List<string> Warnings { get; set; } = new();

    public int TotalFileCount => Files.Count;

    public int TotalFolderCount => Folders.Count;

    public long TotalBytes => Files.Sum(file => file.SizeBytes);
}