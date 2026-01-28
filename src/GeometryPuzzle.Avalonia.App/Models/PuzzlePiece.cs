using Avalonia.Media;
using GeometryPuzzle.Avalonia.App.Enums;

namespace GeometryPuzzle.Avalonia.App.Models;

public sealed class PuzzlePiece : ObservableObject
{
    private double x;
    private double y;
    private bool isSelected;
    private bool isFixed;

    public ShapeType ShapeType { get; init; }

    public double X
    {
        get => x;
        set => Set(ref x, value);
    }

    public double Y
    {
        get => y;
        set => Set(ref y, value);
    }

    public double Size { get; init; } = 50;

    public required IBrush Color { get; init; }

    public bool IsFixed
    {
        get => isFixed;
        set => Set(ref isFixed, value);
    }

    public bool IsSelected
    {
        get => isSelected;
        set => Set(ref isSelected, value);
    }
}