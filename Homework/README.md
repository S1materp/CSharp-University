# Домашние задания по C#

## 8–12 сентября · Фигуры

Откройте `_notebooks/PrintShape.ipynb` в Jupyter с ядром .NET (C#) или в VS Code с Polyglot Notebooks. Выполните ячейки сверху вниз. Примеры вывода уже сохранены.

Методы Get возвращают массив строк, методы Print печатают его. Для ромба и песочных часов размер равен расстоянию от центра до края с учётом центральной клетки. При размере 4 получается квадрат 7 × 7. GetBits хранит по одному биту на клетку. Для восстановления нужны ширина и два разных символа.

## 12–16 октября · Карточная колода

Запустите `_notebooks/DeckCards.ipynb` тем же способом. В примере три игрока получают по шесть карт из колоды на 36 карт. Чтобы изменить раздачу, поменяйте имена в конструкторе Game и число в Deal. Размер колоды задаётся без джокеров. Например, `new Deck(52, 2)` создаёт 54 карты. По правилам примера джокер бьёт обычную карту, старший джокер бьёт младшего.

## 19–24 октября · Генератор паролей

Для сборки всего решения под Windows нужны .NET 10 SDK и компонент MAUI для Windows (`dotnet workload install maui-windows`). Откройте `prjPasswordCreator/prjPasswordCreator.slnx` в Visual Studio и выберите запускаемый проект. Можно запускать проекты по отдельности из папки с этим README.

```powershell
dotnet run --project prjPasswordCreator/cnsPasswordCreator
dotnet run --project prjPasswordCreator/wfaPasswordCreator
dotnet run --project prjPasswordCreator/wpfPasswordCreator
dotnet run --project prjPasswordCreator/mauiPasswordCreator -f net10.0-windows10.0.19041.0
```

Консоль, WinForms и WPF можно запускать без MAUI. Для сборки версии Android с установленными MAUI Android, Android SDK и JDK выполните `dotnet build prjPasswordCreator/mauiPasswordCreator -p:Android=true -f net10.0-android`.

Все интерфейсы используют libPasswordCreator. В консоли для PIN выберите режим 2, в окне оставьте только цифры. Без повторений означает, что символ встречается лишь один раз внутри каждого пароля. Если исключить похожие символы, для цифрового PIN останется восемь цифр. Кнопка копирования помещает в буфер весь список.

Проверка библиотеки запускается командой `dotnet run --file CheckPasswords.cs`. Она проверяет 15 комбинаций групп символов, оба дополнительных параметра и шесть ошибочных наборов настроек.

[Примеры с занятий](https://github.com/Mordornenavizhy/mp2026-241-322)
