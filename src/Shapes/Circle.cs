namespace Lab02.Shapes;

public sealed class Circle : IMovable, IDrawable, IShape
{
    public double Radius { get; }
    public int X { get; private set; }
    public int Y { get; private set; }

    public Circle(double radius)
    {
        if (radius <= 0) throw new ArgumentOutOfRangeException(nameof(radius));
        Radius = radius;
    }

    public void Move(int x, int y) { X += x; Y += y; }
    public void Draw() => Console.WriteLine($"Рисуем окружность радиуса {Radius:F2} в ({X}, {Y})");
    public double GetArea() => Math.PI * Radius * Radius;
    public double GetPerimeter() => 2 * Math.PI * Radius;
}
