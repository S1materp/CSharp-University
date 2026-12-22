namespace DiskAnalyzer.Core;

public class DiskInfo
{
    public string Name { get; set; } = string.Empty;

    public long TotalBytes { get; set; }

    public long FreeBytes { get; set; }

    public long UsedBytes => TotalBytes - FreeBytes;

    public string TotalText => SizeFormatter.Format(TotalBytes);

    public string FreeText => SizeFormatter.Format(FreeBytes);

    public string UsedText => SizeFormatter.Format(UsedBytes);
}