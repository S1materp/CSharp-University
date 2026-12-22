using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using WolvesAndSheep.Core;

namespace WolvesAndSheep.Wpf;

public partial class ReplayWindow : Window
{
    private readonly ReplayManager replay;
    private readonly bool useGrayBoard;

    public ReplayWindow(Game game, bool useGrayBoard)
    {
        InitializeComponent();

        this.useGrayBoard = useGrayBoard;

        replay = new ReplayManager(game);

        UpdateView();
    }

    private void Previous_Click(object sender, RoutedEventArgs e)
    {
        replay.Previous();

        UpdateView();
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        replay.Next();

        UpdateView();
    }

    private void UpdateView()
    {
        ReplayBoard.Children.Clear();

        Game game = replay.CurrentGame;

        for (int row = 0; row < 8; row++)
        {
            for (int column = 0; column < 8; column++)
            {
                Position position = new Position(row, column);
                Piece? piece = game.Board.GetPieceAt(position);

                Border cell = new Border
                {
                    Background = position.IsDarkCell()
                        ? (useGrayBoard
                            ? Brushes.DimGray
                            : Brushes.Peru)
                        : (useGrayBoard
                            ? Brushes.LightGray
                            : Brushes.Wheat)
                };

                if (piece != null)
                {
                    cell.Child = new Ellipse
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

                ReplayBoard.Children.Add(cell);
            }
        }

        StepText.Text =
            $"Ход {replay.CurrentStep} из {replay.TotalSteps}";

        ReplayHistory.ItemsSource = game.History;

        PreviousButton.IsEnabled = replay.CurrentStep > 0;

        NextButton.IsEnabled =
            replay.CurrentStep < replay.TotalSteps;
    }
}