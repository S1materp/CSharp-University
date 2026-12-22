using libPasswordCreator;

namespace wfaPasswordCreator
{
    internal class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }

    class MainForm : Form
    {
        NumericUpDown length = new() { Minimum = 1, Maximum = 128, Value = 16 };
        NumericUpDown count = new() { Minimum = 1, Maximum = 100, Value = 1 };
        TextBox result = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
        CheckBox[] options = new CheckBox[6];

        public MainForm()
        {
            Text = "Генератор паролей";
            Font = new Font("Segoe UI", 11);
            ClientSize = new Size(420, 540);
            MinimumSize = new Size(420, 570);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Controls.Add(new Label { Text = "Длина", Left = 25, Top = 24, AutoSize = true });
            Controls.Add(new Label { Text = "Количество", Left = 215, Top = 24, AutoSize = true });
            length.SetBounds(25, 50, 165, 30);
            count.SetBounds(215, 50, 165, 30);
            string[] labels = { "Строчные буквы (a–z)",
                "Заглавные буквы (A–Z)",
                "Цифры (0–9)",
                "Спецсимволы (!@#…)",
                "Исключить похожие (0O1Il)",
                "Без повторений" };
            for (int i = 0; i < labels.Length; i++)
            {
                options[i] = new CheckBox { Text = labels[i], Checked = i < 4,
                    Left = 25, Top = 95 + i * 32, AutoSize = true };
                Controls.Add(options[i]);
            }
            Button generate = new Button { Text = "Создать", BackColor = Color.FromArgb(18,78,88),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button copy = new Button { Text = "Копировать" };
            generate.SetBounds(25, 300, 165, 42);
            copy.SetBounds(215, 300, 165, 42);
            result.SetBounds(25, 360, 355, 150);
            result.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            generate.Click += Generate;
            copy.Click += (s, e) => { if (result.TextLength > 0) Clipboard.SetText(result.Text); };
            Controls.AddRange([length, count, generate, copy, result]);
            AcceptButton = generate;
        }

        void Generate(object? sender, EventArgs e)
        {
            var creator = new PasswordCreator
            {
                Length = (int)length.Value,
                Lower = options[0].Checked,
                Upper = options[1].Checked,
                Digits = options[2].Checked,
                Special = options[3].Checked,
                ExcludeSimilar = options[4].Checked,
                Unique = options[5].Checked,
            };
            result.Clear();
            try { result.Lines = creator.Create((int)count.Value); }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
        }
    }
}
