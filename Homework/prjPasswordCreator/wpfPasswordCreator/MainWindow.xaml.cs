using libPasswordCreator;
using System.Windows;
namespace wpfPasswordCreator;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Generate(object sender, RoutedEventArgs e)
    {
        Result.Text = "";
        try
        {
            if (!int.TryParse(LengthBox.Text, out int length) ||
                !int.TryParse(CountBox.Text, out int count))
                throw new ArgumentException("Введите целые числа.");

            var creator = new PasswordCreator
            {
                Length = length,
                Lower = LowerBox.IsChecked == true,
                Upper = UpperBox.IsChecked == true,
                Digits = DigitsBox.IsChecked == true,
                Special = SpecialBox.IsChecked == true,
                ExcludeSimilar = ExcludeSimilarBox.IsChecked == true,
                Unique = UniqueBox.IsChecked == true,
            };
            Result.Text = string.Join(Environment.NewLine, creator.Create(count));
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Настройки");
        }
    }

    private void Copy(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(Result.Text))
            Clipboard.SetText(Result.Text);
    }
}
