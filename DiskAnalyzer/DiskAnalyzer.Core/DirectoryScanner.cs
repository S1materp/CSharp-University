namespace DiskAnalyzer.Core;

public class DirectoryScanner
{
    public event EventHandler<ScanProgressEventArgs>? ProgressChanged;

    public ScanResult Scan(string path, ScanMode mode)
    {
        if (!Directory.Exists(path))
        {
            throw new DirectoryNotFoundException(
                "Указанная папка не существует или недоступна"
            );
        }

        ScanResult result = new ScanResult
        {
            RootPath = Path.GetFullPath(path),
            ScanTime = DateTime.Now,
            Mode = mode
        };

        ScanFolder(result.RootPath, result);

        return result;
    }

    private FolderItem ScanFolder(string path, ScanResult result)
    {
        FolderItem folder = new FolderItem
        {
            Name = new DirectoryInfo(path).Name,
            FullPath = path
        };

        ProgressChanged?.Invoke(
            this,
            new ScanProgressEventArgs(path, result.Files.Count)
        );

        foreach (string filePath in GetFiles(path, result))
        {
            try
            {
                FileInfo info = new FileInfo(filePath);

                if (info.Attributes.HasFlag(FileAttributes.ReparsePoint))
                {
                    result.Warnings.Add(
                        "Пропущена точка повторной обработки: " + filePath
                    );

                    continue;
                }

                FileItem file = new FileItem
                {
                    Name = info.Name,
                    FullPath = info.FullName,
                    SizeBytes = info.Length,
                    Extension = info.Extension.ToLowerInvariant(),
                    LastModified = info.LastWriteTime
                };

                result.Files.Add(file);

                folder.SizeBytes += file.SizeBytes;
                folder.FileCount++;
            }
            catch (Exception ex)
                when (ex is IOException || ex is UnauthorizedAccessException)
            {
                result.Warnings.Add(filePath + ": " + ex.Message);
            }
        }

        if (result.Mode == ScanMode.Recursive)
        {
            foreach (string subPath in GetDirectories(path, result))
            {
                try
                {
                    FileAttributes attributes = File.GetAttributes(subPath);

                    if (attributes.HasFlag(FileAttributes.ReparsePoint))
                    {
                        result.Warnings.Add(
                            "Пропущена точка повторной обработки: " + subPath
                        );

                        continue;
                    }

                    FolderItem subFolder = ScanFolder(subPath, result);

                    result.Folders.Add(subFolder);

                    folder.SizeBytes += subFolder.SizeBytes;
                    folder.FileCount += subFolder.FileCount;
                    folder.FolderCount += subFolder.FolderCount + 1;
                }
                catch (Exception ex)
                    when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    result.Warnings.Add(subPath + ": " + ex.Message);
                }
            }
        }

        return folder;
    }

    private string[] GetFiles(string path, ScanResult result)
    {
        try
        {
            return Directory.GetFiles(path);
        }
        catch (Exception ex)
            when (ex is IOException || ex is UnauthorizedAccessException)
        {
            result.Warnings.Add(path + ": " + ex.Message);

            return Array.Empty<string>();
        }
    }

    private string[] GetDirectories(string path, ScanResult result)
    {
        try
        {
            return Directory.GetDirectories(path);
        }
        catch (Exception ex)
            when (ex is IOException || ex is UnauthorizedAccessException)
        {
            result.Warnings.Add(path + ": " + ex.Message);

            return Array.Empty<string>();
        }
    }
}