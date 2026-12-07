namespace Lab02.Shapes;

public static class ShapeOperations
{
    public static void DrawAll(IEnumerable<IDrawable> shapes)
    {
        ArgumentNullException.ThrowIfNull(shapes);
        foreach (var shape in shapes) shape.Draw();
    }

    public static void PrintShapeInfo(IShape shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        Console.WriteLine($"Площадь={shape.GetArea():F2}; периметр={shape.GetPerimeter():F2}");
    }
}
