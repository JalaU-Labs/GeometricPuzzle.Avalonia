using GeometryPuzzle.Avalonia.App.Enums;
using GeometryPuzzle.Avalonia.App.Models;
using System;
using System.Collections.ObjectModel;

namespace GeometryPuzzle.Avalonia.App.ViewModels;

/// <summary>
/// Main ViewModel controlling the puzzle game state.
/// </summary>
public sealed class MainWindowViewModel : ViewModelBase
{
    public string Title => "Geometric Puzzle";
    
    private readonly Random _random = new();

    public ObservableCollection<PuzzlePiece> Pieces { get; } = new();

    private PuzzlePiece? _selectedPiece;
    public PuzzlePiece? SelectedPiece
    {
        get => _selectedPiece;
        private set
        {
            _selectedPiece = value;
            OnPropertyChanged();
        }
    }

    public MainWindowViewModel()
    {
        GenerateRandomPieces();
        SelectFirstPiece();
    }

    private void GenerateRandomPieces()
    {
        const int totalPieces = 10;

        for (int i = 0; i < totalPieces; i++)
        {
            var shape = (ShapeType)_random.Next(0, 3);

            var x = _random.Next(50, 600);
            var y = _random.Next(50, 400);

            Pieces.Add(new PuzzlePiece(shape, x, y));
        }
    }

    private void SelectFirstPiece()
    {
        if (Pieces.Count > 0)
        {
            SelectedPiece = Pieces[0];
        }
    }

    public void SelectNextPiece()
    {
        if (Pieces.Count == 0 || SelectedPiece is null)
            return;

        var currentIndex = Pieces.IndexOf(SelectedPiece);
        var nextIndex = (currentIndex + 1) % Pieces.Count;

        SelectedPiece = Pieces[nextIndex];
    }
}
