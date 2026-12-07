# Лабораторная работа № 2

**Тема:** Интерфейсы. Репозиторий. JSON.  
**Язык:** C# / .NET 8 (Console App).  

## Содержание решения

- `IMovable` и `Point` — перемещение точки; `IDrawable`, `Circle`, `Rectangle` и `DrawAll` — общий контракт рисования.
- `IShape` и его реализация для круга/прямоугольника; `I3DShape : IShape` и `Cube`; вывод площади и периметра через `PrintShapeInfo`.
- Пример «толстого» `IDevice` для демонстрации нарушения ISP; узкие `IPrinter`, `IScanner`, `IFax` и классы `Printer`, `Scanner`, `MultifunctionDevice`.
- `IPayable`, `CreditCard`, `Cash`, общий `ProcessPayment`; `ILogger`, `ConsoleLogger`, `FileLogger`, общий `Work.Perform`.
- `IRepository<T>` и `JsonRepository<T>`: CRUD в JSON-файле; пример на `Book` из предметной области библиотеки.

## Запуск

Нужен .NET 8 SDK. В каталоге `src` выполнить:

```bash
dotnet run
```

Либо открыть `src/Lab02.csproj` в Visual Studio / Rider / VS Code и запустить проект. Приложение пишет тестовые данные в подкаталог `data` рядом с бинарной сборкой, а сообщения файлового логгера — в `work.log`.

## Репозиторий и JSON

`IRepository<T>` отделяет потребителя от способа хранения. `JsonRepository<T>` реализует чтение, добавление, обновление и удаление с помощью `System.Text.Json`. Для реальной многопользовательской ИС JSON-файл не заменяет транзакционную БД: текущая реализация учебная и не рассчитана на конкурентную запись.

## Проверка

В среде подготовки файла отсутствует `dotnet` SDK, поэтому фактическая компиляция здесь не запускалась. Код подготовлен для .NET 8; перед публикацией в GitHub выполните `dotnet build` и `dotnet run`.
