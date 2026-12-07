namespace Lab02.Shapes;

public sealed class Rectangle : IMovable, IDrawable, IShape
{
    public double Width { get; }
    public double Height { get; }
    public int X { get; private set; }
    public int Y { get; private set; }

    public Rectangle(double width, double height)
    {
        if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
        Width = width; Height = height;
    }

    public void Move(int x, int y) { X += x; Y += y; }
    public void Draw() => Console.WriteLine($"Рисуем прямоугольник {Width:F2}x{Height:F2} в ({X}, {Y})");
    public double GetArea() => Width * Height;
    public double GetPerimeter() => 2 * (Width + Height);
}
