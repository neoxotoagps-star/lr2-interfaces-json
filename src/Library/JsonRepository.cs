using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lab02.Library;

/// <summary>Простой файловый репозиторий JSON для учебного прототипа.</summary>
public sealed class JsonRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonRepository(string filePath)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        var directory = Path.GetDirectoryName(Path.GetFullPath(_filePath));
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        if (!File.Exists(_filePath)) File.WriteAllText(_filePath, "[]");
    }

    public IReadOnlyList<T> GetAll() => ReadAll();
    public T? GetById(int id) => ReadAll().FirstOrDefault(x => x.Id == id);

    public void Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var items = ReadAll();
        if (items.Any(x => x.Id == entity.Id)) throw new InvalidOperationException($"Идентификатор {entity.Id} уже существует.");
        items.Add(entity);
        WriteAll(items);
    }

    public bool Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var items = ReadAll();
        var index = items.FindIndex(x => x.Id == entity.Id);
        if (index < 0) return false;
        items[index] = entity;
        WriteAll(items);
        return true;
    }

    public bool Delete(int id)
    {
        var items = ReadAll();
        var removed = items.RemoveAll(x => x.Id == id) > 0;
        if (removed) WriteAll(items);
        return removed;
    }

    private List<T> ReadAll()
    {
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<T>>(json, _options) ?? [];
    }

    private void WriteAll(List<T> items)
    {
        var temporary = _filePath + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(items, _options));
        File.Move(temporary, _filePath, overwrite: true);
    }
}
