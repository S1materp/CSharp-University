using libPasswordCreator;

namespace cnsPasswordCreator
{
    internal class Program
    {
        static int ReadNumber(string text, int value)
        {
            Console.Write($"{text} [{value}] ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) return value;
            if (int.TryParse(input, out int number)) return number;
            throw new ArgumentException("Введите целое число.");
        }

        static bool Ask(string text, bool value)
        {
            Console.Write(text + (value ? " [Д/н] " : " [д/Н] "));
            return Console.ReadLine()?.Trim().ToLowerInvariant() switch
            {
                "д" or "да" or "y" => true,
                "н" or "нет" or "n" => false,
                "" or null => value,
                _ => throw new ArgumentException("Ответьте д или н.")
            };
        }

        static void Main()
        {
            Console.WriteLine("Генератор паролей. Enter оставляет значение по умолчанию.");
            try
            {
                var creator = new PasswordCreator();
                creator.Length = ReadNumber("Длина", 16);
                int count = ReadNumber("Количество", 1);
                int mode = ReadNumber("1 — пароль, 2 — PIN, 3 — свои настройки", 1);
                if (mode == 2)
                    creator.Lower = creator.Upper = creator.Special = false;
                else if (mode == 3)
                {
                    creator.Lower = Ask("Строчные?", true);
                    creator.Upper = Ask("Заглавные?", true);
                    creator.Digits = Ask("Цифры?", true);
                    creator.Special = Ask("Спецсимволы?", true);
                }
                else if (mode != 1) throw new ArgumentException("Нет такого режима.");
                creator.ExcludeSimilar = Ask("Исключить 0O1Il?", false);
                creator.Unique = Ask("Без повторений?", false);
                Console.WriteLine();
                foreach (string password in creator.Create(count))
                    Console.WriteLine(password);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
                Environment.ExitCode = 1;
            }
        }
    }
}
