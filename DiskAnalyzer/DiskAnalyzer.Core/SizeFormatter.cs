namespace DiskAnalyzer.Core;

public static class SizeFormatter
{
    public static string Format(long bytes)
    {
        string[] units = { "Б", "КиБ", "МиБ", "ГиБ", "ТиБ" };

        double size = bytes;
        int index = 0;

        while (size >= 1024 && index < units.Length - 1)
        {
            size /= 1024;
            index++;
        }

        return $"{size:0.##} {units[index]}";
    }
}