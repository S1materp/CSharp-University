using libPasswordCreator;

namespace mauiPasswordCreator;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void Generate(object sender, EventArgs e)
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
                Lower = LowerBox.IsChecked,
                Upper = UpperBox.IsChecked,
                Digits = DigitsBox.IsChecked,
                Special = SpecialBox.IsChecked,
                ExcludeSimilar = ExcludeSimilarBox.IsChecked,
                Unique = UniqueBox.IsChecked,
            };
            Result.Text = string.Join(Environment.NewLine, creator.Create(count));
        }
        catch (ArgumentException ex)
        {
            await DisplayAlertAsync("Настройки", ex.Message, "ОК");
        }
    }

    private async void Copy(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Result.Text))
            await Clipboard.Default.SetTextAsync(Result.Text);
    }
}
