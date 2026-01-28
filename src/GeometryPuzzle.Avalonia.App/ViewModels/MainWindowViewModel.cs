using System;
using System.Collections.ObjectModel;
using Avalonia.Media;
using GeometryPuzzle.Avalonia.App.Enums;
using GeometryPuzzle.Avalonia.App.Models;

namespace GeometryPuzzle.Avalonia.App.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    public string Title => "Geometric Puzzle";
    
    private int selectedPieceIndex = 0;
    private const double MoveStep = 10;

    public ObservableCollection<PuzzlePiece> Pieces { get; } = new();


    public ObservableCollection<ShapeContainer> Containers { get; } = new();

    public MainWindowViewModel()
    {
        InitializeContainers();
        InitializePieces();
        if (Pieces.Count > 0)
        {
            Pieces[0].IsSelected = true;
        }

    }

    private void InitializeContainers()
    {
        Containers.Add(new ShapeContainer { ShapeType = ShapeType.Circle, X = 50, Y = 50 });
        Containers.Add(new ShapeContainer { ShapeType = ShapeType.Square, X = 250, Y = 50 });
        Containers.Add(new ShapeContainer { ShapeType = ShapeType.Triangle, X = 450, Y = 50 });
    }

    private void InitializePieces()
    {
        var random = new Random();

        for (int i = 0; i < 10; i++)
        {
            Pieces.Add(new PuzzlePiece
            {
                ShapeType = (ShapeType)(i % 3),
                X = random.Next(50, 600),
                Y = random.Next(250, 450),
                Color = Brushes.CornflowerBlue
            });
        }
    }
    
    public void SelectNextPiece()
    {
        if (Pieces.Count == 0)
            return;

        Pieces[selectedPieceIndex].IsSelected = false;

        selectedPieceIndex = (selectedPieceIndex + 1) % Pieces.Count;

        Pieces[selectedPieceIndex].IsSelected = true;
    }
    
    public void MoveSelectedPiece(double deltaX, double deltaY)
    {
        var piece = Pieces[selectedPieceIndex];

        if (piece.IsFixed)
            return;

        piece.X += deltaX;
        piece.Y += deltaY;
    }
}