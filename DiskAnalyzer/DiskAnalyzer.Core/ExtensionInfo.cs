namespace DiskAnalyzer.Core;

public class ExtensionInfo
{
    public string Extension { get; set; } = string.Empty;

    public int FileCount { get; set; }

    public long SizeBytes { get; set; }

    public string SizeText => SizeFormatter.Format(SizeBytes);
}