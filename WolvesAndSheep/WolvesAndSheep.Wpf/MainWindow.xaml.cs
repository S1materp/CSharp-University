using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using WolvesAndSheep.Core;

namespace WolvesAndSheep.Wpf;

public partial class MainWindow : Window
{
    private Game game = new Game(new Position(7, 0));
    private Position? selectedPosition;

    private readonly IGameStorage storage = new JsonGameStorage();
    private readonly AppSettings settings = AppSettings.Load();

    public MainWindow()
    {
        InitializeComponent();

        GrayBoardCheckBox.IsChecked = settings.UseGrayBoard;

        GrayBoardCheckBox.Checked += BoardTheme_Changed;
        GrayBoardCheckBox.Unchecked += BoardTheme_Changed;

        game.GameChanged += OnGameChanged;

        UpdateView();
    }

    private void SaveGame_Click(object sender, RoutedEventArgs e)
    {
        SaveFileDialog dialog = new SaveFileDialog
        {
            Filter = "Файл партии (*.json)|*.json",
            FileName = "game.json",
            DefaultExt = ".json",
            AddExtension = true
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                storage.Save(game, dialog.FileName);

                MessageBox.Show("Партия сохранена");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
    }

    private void LoadGame_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog
        {
            Filter = "Файл партии (*.json)|*.json"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                Game loadedGame = storage.Load(dialog.FileName);

                game.GameChanged -= OnGameChanged;

                game = loadedGame;

                game.GameChanged += OnGameChanged;

                selectedPosition = null;

                StartColumnBox.SelectedIndex =
                    game.StartPosition.Column / 2;

                UpdateView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }
    }

    private void OpenReplay_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog
        {
            Filter = "Файл партии (*.json)|*.json"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                Game savedGame = storage.Load(dialog.FileName);

                ReplayWindow window =
                    new ReplayWindow(savedGame, settings.UseGrayBoard);

                window.Owner = this;

                window.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка просмотра: " + ex.Message);
            }
        }
    }

    private void BoardTheme_Changed(object sender, RoutedEventArgs e)
    {
        settings.UseGrayBoard =
            GrayBoardCheckBox.IsChecked == true;

        DrawBoard();

        try
        {
            settings.Save();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Ошибка сохранения настроек: " + ex.Message
            );
        }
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

        if (Keyboard.Modifiers != ModifierKeys.Control)
            return;

        switch (e.Key)
        {
            case Key.N:
                NewGame_Click(this, new RoutedEventArgs());
                break;

            case Key.S:
                SaveGame_Click(this, new RoutedEventArgs());
                break;

            case Key.O:
                LoadGame_Click(this, new RoutedEventArgs());
                break;

            case Key.R:
                OpenReplay_Click(this, new RoutedEventArgs());
                break;

            default:
                return;
        }

        e.Handled = true;
    }

    private void ShowHelp()
    {
        string help =
            "Правила игры:\n\n" +
            "Белая шашка — овца.\n" +
            "Чёрные шашки — волки.\n" +
            "Овца ходит первой.\n" +
            "Волки ходят по диагонали только вперёд.\n" +
            "Овца может ходить вперёд и назад.\n" +
            "Овца побеждает, достигнув верхнего края доски.\n" +
            "Волки побеждают, если овца больше не может ходить.\n\n" +

            "Горячие клавиши:\n" +
            "F1 — справка\n" +
            "Ctrl+N — новая игра\n" +
            "Ctrl+S — сохранение\n" +
            "Ctrl+O — загрузка\n" +
            "Ctrl+R — просмотр партии\n\n" +

            "Командная строка:\n" +
            "dotnet run --project WolvesAndSheep.Cli -- [команда]\n\n" +
            "new <файл> <столбец>\n" +
            "show <файл>\n" +
            "move <файл> <строка> <столбец> <новая строка> <новый столбец>\n" +
            "replay <файл> <номер хода>\n\n" +
            "Координаты от 0 до 7.\n" +
            "Начальные столбцы овцы: 0, 2, 4, 6.";

        MessageBox.Show(help, "Справка");
    }

    private void DrawBoard()
    {
        BoardGrid.Children.Clear();

        List<Position> availableMoves = selectedPosition == null
            ? new List<Position>()
            : game.GetAvailableMoves(selectedPosition);

        Move? lastMove = game.History.Count > 0
            ? game.History[game.History.Count - 1]
            : null;

        for (int row = 0; row < 8; row++)
        {
            for (int column = 0; column < 8; column++)
            {
                Position position = new Position(row, column);
                Piece? piece = game.Board.GetPieceAt(position);

                Button cell = new Button
                {
                    Tag = position,

                    Style = (Style)FindResource("CellStyle"),

                    Background = position.IsDarkCell()
                        ? (settings.UseGrayBoard
                            ? Brushes.DimGray
                            : Brushes.Peru)
                        : (settings.UseGrayBoard
                            ? Brushes.LightGray
                            : Brushes.Wheat)
                };

                if (piece != null)
                {
                    cell.Content = new Ellipse
                    {
                        Width = 42,
                        Height = 42,

                        Fill = piece is Wolf
                            ? Brushes.Black
                            : Brushes.WhiteSmoke,

                        Stroke = Brushes.DimGray,
                        StrokeThickness = 1
                    };
                }

                if (lastMove != null &&
                    (SamePosition(position, lastMove.From) ||
                     SamePosition(position, lastMove.To)))
                {
                    cell.Background = Brushes.Khaki;
                }

                if (selectedPosition != null &&
                    SamePosition(position, selectedPosition))
                {
                    cell.Background = Brushes.Goldenrod;
                }

                if (availableMoves.Any(
                    move => SamePosition(move, position)))
                {
                    cell.Content = new Ellipse
                    {
                        Width = 14,
                        Height = 14,
                        Fill = Brushes.LightGreen
                    };
                }

                cell.Click += Cell_Click;

                BoardGrid.Children.Add(cell);
            }
        }
    }

    private void Cell_Click(object sender, RoutedEventArgs e)
    {
        if (game.Winner != null)
            return;

        Button button = (Button)sender;
        Position position = (Position)button.Tag;

        if (selectedPosition != null)
        {
            List<Position> moves =
                game.GetAvailableMoves(selectedPosition);

            if (moves.Any(move => SamePosition(move, position)))
            {
                Position from = selectedPosition;

                selectedPosition = null;

                game.TryMove(from, position);

                return;
            }
        }

        if (game.GetAvailableMoves(position).Count > 0)
            selectedPosition = position;
        else
            selectedPosition = null;

        DrawBoard();
    }

    private void NewGame_Click(object sender, RoutedEventArgs e)
    {
        int column = StartColumnBox.SelectedIndex * 2;

        game.GameChanged -= OnGameChanged;

        game = new Game(new Position(7, column));

        game.GameChanged += OnGameChanged;

        selectedPosition = null;

        UpdateView();
    }

    private void OnGameChanged(object? sender, EventArgs e)
    {
        UpdateView();
    }

    private void UpdateView()
    {
        DrawBoard();

        HistoryList.ItemsSource = game.History;

        if (game.Winner == PlayerSide.Sheep)
            StatusText.Text = "Овца победила!";
        else if (game.Winner == PlayerSide.Wolves)
            StatusText.Text = "Волки победили!";
        else if (game.CurrentPlayer == PlayerSide.Sheep)
            StatusText.Text = "Ход овцы";
        else
            StatusText.Text = "Ход волков";
    }

    private bool SamePosition(Position first, Position second)
    {
        return first.Row == second.Row &&
               first.Column == second.Column;
    }
}