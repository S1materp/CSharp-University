using DiskAnalyzer.Core;

DirectoryScanner scanner = new DirectoryScanner();
DiskService diskService = new DiskService();
IReportStorage storage = new JsonReportStorage();

try
{
    if (args.Length == 0 || args[0] == "--help")
    {
        PrintHelp();
        return 0;
    }

    switch (args[0])
    {
        case "disks" when args.Length == 1:
            {
                foreach (DiskInfo disk in diskService.GetDisks())
                {
                    Console.WriteLine("Диск: " + disk.Name);
                    Console.WriteLine("Общий объём: " + disk.TotalText);
                    Console.WriteLine("Занято: " + disk.UsedText);
                    Console.WriteLine("Свободно: " + disk.FreeText);
                    Console.WriteLine();
                }

                break;
            }

        case "scan" when args.Length == 3 || args.Length == 4:
            {
                if (args.Length == 4 && args[3] != "--top-level")
                {
                    PrintHelp();
                    return 1;
                }

                ScanMode mode = args.Length == 4
                    ? ScanMode.TopLevel
                    : ScanMode.Recursive;

                ScanResult result = scanner.Scan(args[1], mode);

                storage.Save(result, args[2]);

                PrintReport(result);

                Console.WriteLine(
                    "\nОтчёт сохранён: " + args[2]
                );

                break;
            }

        case "show" when args.Length == 2:
            {
                ScanResult result = storage.Load(args[1]);

                PrintReport(result);

                break;
            }

        default:
            PrintHelp();
            return 1;
    }

    return 0;
}
catch (Exception ex)
{
    Console.WriteLine("Ошибка: " + ex.Message);

    return 1;
}

static void PrintReport(ScanResult result)
{
    Console.WriteLine("\nРЕЗУЛЬТАТЫ АНАЛИЗА");
    Console.WriteLine("Папка: " + result.RootPath);
    Console.WriteLine("Дата: " + result.ScanTime);
    Console.WriteLine("Режим: " + result.Mode);
    Console.WriteLine("Файлов: " + result.TotalFileCount);
    Console.WriteLine("Папок: " + result.TotalFolderCount);

    Console.WriteLine(
        "Размер: " + SizeFormatter.Format(result.TotalBytes)
    );

    Console.WriteLine(
        "Предупреждений: " + result.Warnings.Count
    );

    Console.WriteLine("\nСамые большие файлы:");

    foreach (FileItem file in ScanStatistics.GetLargestFiles(result))
    {
        Console.WriteLine(file.Name + " — " + file.SizeText);
    }

    Console.WriteLine("\nСамые большие папки:");

    foreach (FolderItem folder in ScanStatistics.GetLargestFolders(result))
    {
        Console.WriteLine(folder.FullPath + " — " + folder.SizeText);
    }

    Console.WriteLine("\nСтатистика по расширениям:");

    foreach (ExtensionInfo info in ScanStatistics.GetExtensions(result))
    {
        Console.WriteLine(
            info.Extension + ": " +
            info.FileCount + " файлов, " +
            info.SizeText
        );
    }

    if (result.Warnings.Count > 0)
    {
        Console.WriteLine("\nПредупреждения:");

        foreach (string warning in result.Warnings.Take(10))
        {
            Console.WriteLine(warning);
        }
    }
}

static void PrintHelp()
{
    Console.WriteLine("Анализатор дискового пространства");
    Console.WriteLine();
    Console.WriteLine("disks — информация о дисках");
    Console.WriteLine("scan <папка> <отчёт.json> — полный анализ");
    Console.WriteLine("scan <папка> <отчёт.json> --top-level — поверхностный анализ");
    Console.WriteLine("show <отчёт.json> — просмотр отчёта");
    Console.WriteLine("--help — справка");
}