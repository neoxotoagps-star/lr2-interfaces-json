using Lab02.Devices;
using Lab02.Logging;
using Lab02.Payments;
using Lab02.Shapes;
using Lab02.Library;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Лабораторная работа № 2 — интерфейсы, репозиторий и JSON");

// Задание 1: интерфейсы и полиморфный вызов Draw.
var point = new Point(2, 3);
point.Move(5, -1);
Console.WriteLine($"Точка после перемещения: ({point.X}, {point.Y})");
List<IDrawable> drawings = [new Circle(2), new Rectangle(3, 4)];
ShapeOperations.DrawAll(drawings);

// Задание 2: общая геометрическая абстракция и наследование интерфейсов.
ShapeOperations.PrintShapeInfo(new Circle(2));
ShapeOperations.PrintShapeInfo(new Rectangle(3, 4));
var cube = new Cube(2);
Console.WriteLine($"Куб: площадь грани={cube.GetArea():F2}; периметр грани={cube.GetPerimeter():F2}; объём={cube.GetVolume():F2}");

// Задание 3: классический «толстый» контракт для демонстрации проблемы ISP.
IDevice legacyPrinter = new LegacyPrinter();
legacyPrinter.Print("Тестовая страница");
legacyPrinter.Scan(); // legacy-контракт вынуждает принтер иметь ненужный метод.
// Разделённые интерфейсы позволяют клиенту запрашивать только нужные функции.
IPrinter printer = new Printer(); printer.Print("Заявление читателя");
IScanner scanner = new Scanner(); scanner.Scan();
var multifunction = new MultifunctionDevice();
multifunction.Print("Справка"); multifunction.Scan(); multifunction.SendFax("+70000000000", "Факс");

// Задание 4: замена реализации через интерфейсы.
PaymentOperations.ProcessPayment(new CreditCard(), 1250.50m);
PaymentOperations.ProcessPayment(new Cash(), 75m);
Work.Perform(new ConsoleLogger());
var logPath = Path.Combine(AppContext.BaseDirectory, "work.log");
Work.Perform(new FileLogger(logPath));

// Репозиторий и JSON: сохранить/прочитать тестовую книгу в локальном файле.
var dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
Directory.CreateDirectory(dataDirectory);
var bookRepository = new JsonRepository<Book>(Path.Combine(dataDirectory, "books.json"));
var book = new Book(1, "978-5-00000-000-1", "Введение в библиотечные системы", "Учебное издательство");
bookRepository.Add(book);
var loadedBook = bookRepository.GetById(1);
Console.WriteLine(loadedBook is null ? "Книга не найдена" : $"JSON-репозиторий: {loadedBook.Title}");
