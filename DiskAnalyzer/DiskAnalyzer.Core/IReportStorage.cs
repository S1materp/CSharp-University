namespace DiskAnalyzer.Core;

public interface IReportStorage
{
    void Save(ScanResult result, string path);

    ScanResult Load(string path);
}