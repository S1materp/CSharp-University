using System.Text.Json;
using System.Text.Json.Serialization;

namespace DiskAnalyzer.Core;

public class JsonReportStorage : IReportStorage
{
    private readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public void Save(ScanResult result, string path)
    {
        string json = JsonSerializer.Serialize(result, options);

        File.WriteAllText(path, json);
    }

    public ScanResult Load(string path)
    {
        string json = File.ReadAllText(path);

        ScanResult? result =
            JsonSerializer.Deserialize<ScanResult>(json, options);

        if (result == null ||
            string.IsNullOrWhiteSpace(result.RootPath) ||
            result.Files == null ||
            result.Folders == null ||
            result.Warnings == null)
        {
            throw new InvalidDataException(
                "Некорректный файл отчёта"
            );
        }

        return result;
    }
}