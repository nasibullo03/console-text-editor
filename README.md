# console-text-editor

Учебный консольный редактор текстов на C# / .NET 5.0 с реализацией паттерна Memento, XML-сериализацией и управлением параметрами консольного окна Windows через P/Invoke.

## Основные компоненты

- **Паттерн Memento** (`IMemento.cs`, `UserTextsMemento.cs`):
  - `UserText` и `UserTexts` — хранение текстовых записей с датой создания и изменения.
  - `UserTextsMemento` (`IMemento`) — снимок состояния списка записей.
  - `Memory` — история изменений на основе `Stack<IMemento>` с операциями `Backup()` и `Undo()`.
- **XML-сериализация** (`SerializeFile.cs`, `DeserializeFile.cs`):
  - Сохранение и загрузка снимков состояния с помощью `XmlSerializer` и потокового чтения/записи в `using (FileStream ...)`.
- **Консольный UI и ввод** (`Menu.cs`, `TextEditor.cs`, `ConsoleWindow.cs`):
  - Цветное интерактивное меню и посимвольный ввод текста с перемещением курсора в консольном буфере.
  - Управление режимом `QuickEdit` консоли Windows через вызовы WinAPI `kernel32.dll` (`GetStdHandle`, `GetConsoleMode`, `SetConsoleMode`).

## Структура проекта

- `Console Text Editor.sln` — решение Visual Studio.
- `Console Text Editor/Program.cs` — точка входа.
- `Console Text Editor/Menu.cs` — навигация и отображение меню в консоли.
- `Console Text Editor/TextEditor.cs` — построчное и посимвольное редактирование в консольном буфере.
- `Console Text Editor/IMemento.cs`, `UserTextsMemento.cs` — реализация паттерна Memento и отката состояния.
- `Console Text Editor/SerializeFile.cs`, `DeserializeFile.cs` — XML-сериализация и десериализация состояния.
- `Console Text Editor/ConsoleWindow.cs` — P/Invoke-обёртка над WinAPI `kernel32.dll`.

## Сборка и запуск

```bash
dotnet build "Console Text Editor/Console Text Editor.csproj"
dotnet run --project "Console Text Editor/Console Text Editor.csproj"
```
