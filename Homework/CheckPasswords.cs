#:property PublishAot=false
#:project ./prjPasswordCreator/libPasswordCreator/libPasswordCreator.csproj
using libPasswordCreator;

int checkedCount = 0;
for (int mask = 1; mask < 16; mask++)
foreach (bool exclude in new[] { false, true })
foreach (bool unique in new[] { false, true })
{
    var creator = new PasswordCreator
    {
        Lower = (mask & 1) != 0,
        Upper = (mask & 2) != 0,
        Digits = (mask & 4) != 0,
        Special = (mask & 8) != 0,
        Length = 8, Unique = unique, ExcludeSimilar = exclude
    };

    foreach (string s in creator.Create(100))
    {
        if (s.Length != 8 || s.Any(char.IsLower) != creator.Lower ||
            s.Any(char.IsUpper) != creator.Upper || s.Any(char.IsDigit) != creator.Digits ||
            s.Any(c => !char.IsLetterOrDigit(c)) != creator.Special ||
            (unique && s.Distinct().Count() != 8) || (exclude && s.Any(c => "0O1Il".Contains(c))))
            throw new Exception($"Ошибка при маске {mask}");
        checkedCount++;
    }
}

void ExpectError(Action action)
{
    try { action(); }
    catch (ArgumentException) { return; }
    throw new Exception("Пропущена ошибка параметров");
}

ExpectError(() => new PasswordCreator { Length = 3 }.Create());
ExpectError(() => new PasswordCreator { Length = 129 }.Create());
ExpectError(() => new PasswordCreator { Upper = false, Lower = false, Special = false, Digits = false }.Create());
ExpectError(() => new PasswordCreator { Length = 128, Unique = true }.Create());
ExpectError(() => new PasswordCreator().Create(0));
ExpectError(() => new PasswordCreator().Create(101));
Console.WriteLine($"Проверено паролей — {checkedCount}. Проверки неверных параметров пройдены.");
