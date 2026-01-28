using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media;
using GeometryPuzzle.Avalonia.App.Enums;
using GeometryPuzzle.Avalonia.App.Models;

namespace GeometryPuzzle.Avalonia.App.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    public string Title => "Geometric Puzzle";
    
    private int _selectedPieceIndex;

    public ObservableCollection<PuzzlePiece> Pieces { get; } = new();
    public ObservableCollection<ShapeContainer> Containers { get; } = new();


    public MainWindowViewModel()
    {
        InitializeContainers();
        InitializePieces();
        SelectFirstAvailablePiece();
    }

    private void SelectFirstAvailablePiece()
    {
        if (Pieces.Count > 0)
        {
             _selectedPieceIndex = 0;
             if (Pieces[_selectedPieceIndex].IsFixed)
             {
                 SelectNextPiece();
             }
             else
             {
                 Pieces[_selectedPieceIndex].IsSelected = true;
             }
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
                ShapeType = (ShapeType)random.Next(0, 3),
                X = random.Next(50, 700),
                Y = random.Next(250, 500),
                Color = Brushes.CornflowerBlue
            });
        }
    }

    
    public void SelectNextPiece()
    {
        if (Pieces.Count == 0 || Pieces.All(p => p.IsFixed))
            return;

        Pieces[_selectedPieceIndex].IsSelected = false;

        do
        {
            _selectedPieceIndex = (_selectedPieceIndex + 1) % Pieces.Count;
        } while (Pieces[_selectedPieceIndex].IsFixed);

        Pieces[_selectedPieceIndex].IsSelected = true;
    }

    public void SelectPiece(PuzzlePiece piece)
    {
        if (piece.IsFixed) return;

        var index = Pieces.IndexOf(piece);
        if (index >= 0 && index != _selectedPieceIndex)
        {
            Pieces[_selectedPieceIndex].IsSelected = false;
            _selectedPieceIndex = index;
            Pieces[_selectedPieceIndex].IsSelected = true;
        }
    }
    
    public void MoveSelectedPiece(double deltaX, double deltaY)
    {
        if (_selectedPieceIndex < 0 || _selectedPieceIndex >= Pieces.Count) return;
        
        var piece = Pieces[_selectedPieceIndex];

        if (piece.IsFixed)
            return;

        piece.X += deltaX;
        piece.Y += deltaY;
    }

    public void TryDropPiece()
    {
        if (_selectedPieceIndex < 0 || _selectedPieceIndex >= Pieces.Count) return;

        var piece = Pieces[_selectedPieceIndex];
        if (piece.IsFixed) return;

        var container = Containers.FirstOrDefault(c => c.ShapeType == piece.ShapeType);
        if (container != null)
        {
            // Check if piece is roughly inside the container
            double pieceCenterX = piece.X + piece.Size / 2;
            double pieceCenterY = piece.Y + piece.Size / 2;

            if (pieceCenterX >= container.X && pieceCenterX <= container.X + container.Width &&
                pieceCenterY >= container.Y && pieceCenterY <= container.Y + container.Height)
            {
                piece.IsFixed = true;
                piece.Color = Brushes.Green; // Indicate success
                piece.IsSelected = false;
                
                // Snap to center of container (optional but looks better)
                piece.X = container.X + (container.Width - piece.Size) / 2;
                piece.Y = container.Y + (container.Height - piece.Size) / 2;

                SelectNextPiece();
            }
        }
    }
}