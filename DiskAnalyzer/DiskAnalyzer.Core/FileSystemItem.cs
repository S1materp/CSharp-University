using System.Text.Json.Serialization;

namespace DiskAnalyzer.Core;

public abstract class FileSystemItem
{
    public string Name { get; set; } = string.Empty;

    public string FullPath { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    [JsonIgnore]
    public string SizeText => SizeFormatter.Format(SizeBytes);
}