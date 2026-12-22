using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using DiskAnalyzer.Core;

namespace DiskAnalyzer.Wpf;

public partial class MainWindow : Window
{
    private readonly DirectoryScanner scanner = new();
    private readonly DiskService diskService = new();

    private readonly IReportStorage storage = new JsonReportStorage();
    private readonly AppSettings settings = AppSettings.Load();

    private ScanResult? currentResult;

    private DateTime lastProgressUpdate = DateTime.MinValue;

    public MainWindow()
    {
        InitializeComponent();

        ModeBox.SelectedIndex = settings.UseTopLevel ? 1 : 0;

        ModeBox.SelectionChanged += ModeBox_SelectionChanged;

        DisksGrid.ItemsSource = diskService.GetDisks();

        scanner.ProgressChanged += Scanner_ProgressChanged;
    }

    private void ModeBox_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        settings.UseTopLevel = ModeBox.SelectedIndex == 1;

        try
        {
            settings.Save();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка настроек: " + ex.Message);
        }
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        OpenFolderDialog dialog = new OpenFolderDialog
        {
            Title = "Выберите папку для анализа"
        };

        if (dialog.ShowDialog() == true)
        {
            PathBox.Text = dialog.FolderName;
        }
    }

    private async void Scan_Click(object sender, RoutedEventArgs e)
    {
        if (!ScanButton.IsEnabled)
            return;

        string path = PathBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(path))
        {
            MessageBox.Show("Сначала выберите папку");
            return;
        }

        ScanMode mode = ModeBox.SelectedIndex == 0
            ? ScanMode.Recursive
            : ScanMode.TopLevel;

        ScanButton.IsEnabled = false;
        BrowseButton.IsEnabled = false;
        ModeBox.IsEnabled = false;
        PathBox.IsEnabled = false;
        SaveButton.IsEnabled = false;
        LoadButton.IsEnabled = false;

        StatusText.Text = "Выполняется анализ...";

        try
        {
            currentResult = await Task.Run(
                () => scanner.Scan(path, mode)
            );

            ShowResult(currentResult);

            DisksGrid.ItemsSource = diskService.GetDisks();

            StatusText.Text = "Анализ завершён";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка анализа: " + ex.Message);

            StatusText.Text = "Ошибка анализа";
        }
        finally
        {
            ScanButton.IsEnabled = true;
            BrowseButton.IsEnabled = true;
            ModeBox.IsEnabled = true;
            PathBox.IsEnabled = true;

            SaveButton.IsEnabled = currentResult != null;
            LoadButton.IsEnabled = true;
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (currentResult == null || !SaveButton.IsEnabled)
            return;

        SaveFileDialog dialog = new SaveFileDialog
        {
            Filter = "JSON отчёт (*.json)|*.json",
            FileName = "report.json",
            DefaultExt = ".json",
            AddExtension = true
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                storage.Save(currentResult, dialog.FileName);

                StatusText.Text = "Отчёт сохранён";

                MessageBox.Show("Отчёт успешно сохранён");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
    }

    private void Load_Click(object sender, RoutedEventArgs e)
    {
        if (!LoadButton.IsEnabled)
            return;

        OpenFileDialog dialog = new OpenFileDialog
        {
            Filter = "JSON отчёт (*.json)|*.json"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                currentResult = storage.Load(dialog.FileName);

                ShowResult(currentResult);

                SaveButton.IsEnabled = true;

                StatusText.Text =
                    $"Загружен отчёт от {currentResult.ScanTime:g}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }
    }

    private void Scanner_ProgressChanged(
        object? sender,
        ScanProgressEventArgs e)
    {
        if ((DateTime.UtcNow - lastProgressUpdate)
            .TotalMilliseconds < 100)
        {
            return;
        }

        lastProgressUpdate = DateTime.UtcNow;

        Dispatcher.BeginInvoke(new Action(() =>
        {
            StatusText.Text =
                $"Файлов: {e.FileCount}. Анализ: {e.CurrentPath}";
        }));
    }

    private void ShowResult(ScanResult result)
    {
        PathBox.Text = result.RootPath;

        ModeBox.SelectedIndex =
            result.Mode == ScanMode.Recursive ? 0 : 1;

        SummaryText.Text =
            $"Размер: {SizeFormatter.Format(result.TotalBytes)} | " +
            $"Файлов: {result.TotalFileCount} | " +
            $"Папок: {result.TotalFolderCount} | " +
            $"Предупреждений: {result.Warnings.Count}";

        FilesGrid.ItemsSource =
            ScanStatistics.GetLargestFiles(result);

        FoldersGrid.ItemsSource =
            ScanStatistics.GetLargestFolders(result);

        ExtensionsGrid.ItemsSource =
            ScanStatistics.GetExtensions(result);

        WarningsList.ItemsSource = result.Warnings;
    }

    private void Window_PreviewKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key == Key.F1)
        {
            ShowHelp();

            e.Handled = true;
            return;
        }

        if (e.Key == Key.F5)
        {
            Scan_Click(this, new RoutedEventArgs());

            e.Handled = true;
            return;
        }

        if (Keyboard.Modifiers != ModifierKeys.Control)
            return;

        switch (e.Key)
        {
            case Key.B:
                if (BrowseButton.IsEnabled)
                    Browse_Click(this, new RoutedEventArgs());
                break;

            case Key.S:
                Save_Click(this, new RoutedEventArgs());
                break;

            case Key.O:
                Load_Click(this, new RoutedEventArgs());
                break;

            default:
                return;
        }

        e.Handled = true;
    }

    private void ShowHelp()
    {
        string help =
            "Анализатор дискового пространства\n\n" +

            "Выберите папку и режим анализа.\n" +
            "Полный режим включает вложенные папки.\n" +
            "Поверхностный режим анализирует только выбранную папку.\n\n" +

            "Горячие клавиши:\n" +
            "F1 — справка\n" +
            "F5 — начать анализ\n" +
            "Ctrl+B — выбрать папку\n" +
            "Ctrl+S — сохранить отчёт\n" +
            "Ctrl+O — загрузить отчёт\n\n" +

            "Командная строка:\n" +
            "dotnet run --project DiskAnalyzer.Cli -- [команда]\n\n" +
            "disks — информация о дисках\n" +
            "scan <папка> <файл.json> — полный анализ\n" +
            "scan <папка> <файл.json> --top-level — поверхностный анализ\n" +
            "show <файл.json> — просмотр отчёта\n" +
            "--help — справка";

        MessageBox.Show(help, "Справка");
    }
}