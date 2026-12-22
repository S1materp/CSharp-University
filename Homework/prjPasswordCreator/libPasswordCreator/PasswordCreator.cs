using System.Security.Cryptography;

namespace libPasswordCreator
{
    public class PasswordCreator
    {
        public int Length { get; set; } = 16;
        public bool Lower { get; set; } = true;
        public bool Upper { get; set; } = true;
        public bool Digits { get; set; } = true;
        public bool Special { get; set; } = true;
        public bool ExcludeSimilar { get; set; }
        public bool Unique { get; set; }

        public string Create()
        {
            var groups = new List<string>();
            if (Lower) groups.Add("abcdefghijklmnopqrstuvwxyz");
            if (Upper) groups.Add("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
            if (Digits) groups.Add("0123456789");
            if (Special) groups.Add("!@#$%^&*()-_=+?");

            if (groups.Count == 0)
                throw new ArgumentException("Выберите хотя бы одну группу символов.");
            if (Length < groups.Count || Length > 128)
                throw new ArgumentException($"Длина должна быть от {groups.Count} до 128.");

            if (ExcludeSimilar)
                for (int i = 0; i < groups.Count; i++)
                    groups[i] = string.Concat(groups[i].Where(c => !"0O1Il".Contains(c)));

            var alphabet = string.Concat(groups).ToList();
            if (Unique && Length > alphabet.Count)
                throw new ArgumentException($"Без повторений доступно только {alphabet.Count} символов.");

            char[] password = new char[Length];
            // Берём по одному символу каждой выбранной группы.
            for (int i = 0; i < groups.Count; i++)
            {
                string group = groups[i];
                password[i] = group[RandomNumberGenerator.GetInt32(group.Length)];
                if (Unique) alphabet.Remove(password[i]);
            }

            for (int i = groups.Count; i < Length; i++)
            {
                int index = RandomNumberGenerator.GetInt32(alphabet.Count);
                password[i] = alphabet[index];
                if (Unique) alphabet.RemoveAt(index);
            }

            RandomNumberGenerator.Shuffle(password.AsSpan());
            return new string(password);
        }

        public string[] Create(int count)
        {
            if (count < 1 || count > 100)
                throw new ArgumentException("Укажите количество от 1 до 100.");
            string[] result = new string[count];
            for (int i = 0; i < count; i++) result[i] = Create();
            return result;
        }
    }
}
