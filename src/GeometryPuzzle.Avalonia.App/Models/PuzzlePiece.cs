using System;
using GeometryPuzzle.Avalonia.App.Enums;

namespace GeometryPuzzle.Avalonia.App.Models;

/// <summary>
/// Represents a geometric piece within the puzzle.
/// This class is UI-agnostic and contains only domain state.
/// </summary>
public sealed class PuzzlePiece
{
    public Guid Id { get; } = Guid.NewGuid();

    public ShapeType Shape { get; }

    public double X { get; private set; }

    public double Y { get; private set; }

    public bool IsFixed { get; private set; }

    public PuzzlePiece(ShapeType shape, double initialX, double initialY)
    {
        Shape = shape;
        X = initialX;
        Y = initialY;
    }

    public void Move(double deltaX, double deltaY)
    {
        if (IsFixed)
            return;

        X += deltaX;
        Y += deltaY;
    }

    public void Fix()
    {
        IsFixed = true;
    }
}
