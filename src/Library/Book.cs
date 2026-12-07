namespace Lab02.Library;

public sealed record Book(int Id, string Isbn, string Title, string Publisher) : IEntity;
