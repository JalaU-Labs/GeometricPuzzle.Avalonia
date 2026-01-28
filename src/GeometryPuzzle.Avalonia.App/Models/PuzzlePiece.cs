using Avalonia.Media;
using GeometryPuzzle.Avalonia.App.Enums;

namespace GeometryPuzzle.Avalonia.App.Models;

public sealed class PuzzlePiece : ObservableObject
{
    public ShapeType ShapeType { get; init; }

    private double _x;
    public double X
    {
        get => _x;
        set => Set(ref _x, value);
    }

    private double _y;
    public double Y
    {
        get => _y;
        set => Set(ref _y, value);
    }

    public double Size { get; init; } = 50;

    private IBrush _color = Brushes.CornflowerBlue;
    public IBrush Color
    {
        get => _color;
        set => Set(ref _color, value);
    }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set => Set(ref _isSelected, value);
    }

    private bool _isFixed;
    public bool IsFixed
    {
        get => _isFixed;
        set => Set(ref _isFixed, value);
    }
}