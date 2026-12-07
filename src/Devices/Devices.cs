namespace Lab02.Devices;

public sealed class LegacyPrinter : IDevice
{
    public void Print(string document) => Console.WriteLine($"[Legacy printer] печать: {document}");
    public void Scan() => throw new NotSupportedException("У принтера нет функции сканирования");
    public void SendFax(string number, string document) => throw new NotSupportedException("У принтера нет факса");
}

public sealed class Printer : IPrinter
{
    public void Print(string document) => Console.WriteLine($"Печать: {document}");
}

public sealed class Scanner : IScanner
{
    public void Scan() => Console.WriteLine("Сканирование документа выполнено");
}

public sealed class MultifunctionDevice : IPrinter, IScanner, IFax
{
    public void Print(string document) => Console.WriteLine($"МФУ: печать «{document}»");
    public void Scan() => Console.WriteLine("МФУ: сканирование выполнено");
    public void SendFax(string number, string document) => Console.WriteLine($"МФУ: факс отправлен на {number}: {document}");
}
