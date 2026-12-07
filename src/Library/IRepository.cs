namespace Lab02.Library;

public interface IEntity
{
    int Id { get; }
}

// Абстракция хранения не привязана к конкретной реализации файловой системы.
public interface IRepository<T> where T : class, IEntity
{
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    void Add(T entity);
    bool Update(T entity);
    bool Delete(int id);
}
