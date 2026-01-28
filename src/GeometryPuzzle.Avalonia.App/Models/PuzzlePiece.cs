using GeometryPuzzle.Avalonia.App.Enums;
using Avalonia.Media;

namespace GeometryPuzzle.Avalonia.App.Models;

public sealed class PuzzlePiece
{
    public ShapeType ShapeType { get; init; }

    public double X { get; set; }
    public double Y { get; set; }

    public double Size { get; init; } = 50;

    public required IBrush Color { get; init; }

    public bool IsFixed { get; set; }
    public bool IsSelected { get; set; }
}