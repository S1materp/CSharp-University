namespace DiskAnalyzer.Core;

public class ScanProgressEventArgs : EventArgs
{
    public string CurrentPath { get; }

    public int FileCount { get; }

    public ScanProgressEventArgs(string currentPath, int fileCount)
    {
        CurrentPath = currentPath;
        FileCount = fileCount;
    }
}