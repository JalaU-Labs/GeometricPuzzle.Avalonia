using GeometryPuzzle.Avalonia.App.Enums;

namespace GeometryPuzzle.Avalonia.App.Models;

public sealed class ShapeContainer : ObservableObject
{
    public ShapeType ShapeType { get; init; }

    public double X { get; init; }
    public double Y { get; init; }

    public double Width { get; init; } = 120;
    public double Height { get; init; } = 120;
}
