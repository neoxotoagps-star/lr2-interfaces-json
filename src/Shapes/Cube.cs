namespace Lab02.Shapes;

public sealed class Cube : I3DShape
{
    public double Side { get; }
    public Cube(double side)
    {
        if (side <= 0) throw new ArgumentOutOfRangeException(nameof(side));
        Side = side;
    }
    // IShape для куба описывает двумерную грань; объём добавлен через I3DShape.
    public double GetArea() => Side * Side;
    public double GetPerimeter() => 4 * Side;
    public double GetVolume() => Side * Side * Side;
}
