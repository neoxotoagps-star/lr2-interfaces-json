namespace Lab02.Shapes;

public sealed class Point : IMovable
{
    public int X { get; private set; }
    public int Y { get; private set; }

    public Point(int x, int y) { X = x; Y = y; }

    // x и y трактуются как смещение относительно текущего положения.
    public void Move(int x, int y) { X += x; Y += y; }
}
