using System;
using System.IO;
using System.Text.Json;

namespace WolvesAndSheep.Wpf;

public class AppSettings
{
    private static readonly string settingsPath = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData
        ),
        "WolvesAndSheep",
        "settings.json"
    );

    public bool UseGrayBoard { get; set; }

    public void Save()
    {
        Directory.CreateDirectory(
            Path.GetDirectoryName(settingsPath)!
        );

        string json = JsonSerializer.Serialize(this);

        File.WriteAllText(settingsPath, json);
    }

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(settingsPath))
            {
                string json = File.ReadAllText(settingsPath);

                return JsonSerializer.Deserialize<AppSettings>(json)
                    ?? new AppSettings();
            }
        }
        catch (Exception)
        {
            return new AppSettings();
        }

        return new AppSettings();
    }
}