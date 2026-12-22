namespace DiskAnalyzer.Core;

public class FileItem : FileSystemItem
{
    public string Extension { get; set; } = string.Empty;

    public DateTime LastModified { get; set; }
}