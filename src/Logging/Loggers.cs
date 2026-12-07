namespace Lab02.Logging;

public sealed class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine($"[LOG] {message}");
}

public sealed class FileLogger : ILogger
{
    private readonly string _path;
    public FileLogger(string path) => _path = path ?? throw new ArgumentNullException(nameof(path));
    public void Log(string message)
    {
        var line = $"{DateTimeOffset.Now:O} {message}{Environment.NewLine}";
        File.AppendAllText(_path, line);
    }
}

public static class Work
{
    public static void Perform(ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        logger.Log("Начало операции");
        logger.Log("Операция завершена");
    }
}
