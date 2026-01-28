using FluentAssertions;
using GeometryPuzzle.Avalonia.App.Models;
using Avalonia.Media;
using Xunit;

namespace GeometryPuzzle.Avalonia.Tests.Models;

public class PuzzlePieceTests
{
    [Fact]
    public void X_ShouldNotifyPropertyChanged_WhenChanged()
    {
        // Arrange
        var piece = new PuzzlePiece { Color = Brushes.Red };
        using var monitoredPiece = piece.Monitor();

        // Act
        piece.X = 100;

        // Assert
        monitoredPiece.Should().RaisePropertyChangeFor(p => p.X);
        piece.X.Should().Be(100);
    }

    [Fact]
    public void Y_ShouldNotifyPropertyChanged_WhenChanged()
    {
        // Arrange
        var piece = new PuzzlePiece { Color = Brushes.Red };
        using var monitoredPiece = piece.Monitor();

        // Act
        piece.Y = 200;

        // Assert
        monitoredPiece.Should().RaisePropertyChangeFor(p => p.Y);
        piece.Y.Should().Be(200);
    }

    [Fact]
    public void IsSelected_ShouldNotifyPropertyChanged_WhenChanged()
    {
        // Arrange
        var piece = new PuzzlePiece { Color = Brushes.Red };
        using var monitoredPiece = piece.Monitor();

        // Act
        piece.IsSelected = true;

        // Assert
        monitoredPiece.Should().RaisePropertyChangeFor(p => p.IsSelected);
        piece.IsSelected.Should().BeTrue();
    }

    [Fact]
    public void IsFixed_ShouldNotifyPropertyChanged_WhenChanged()
    {
        // Arrange
        var piece = new PuzzlePiece { Color = Brushes.Red };
        using var monitoredPiece = piece.Monitor();

        // Act
        piece.IsFixed = true;

        // Assert
        monitoredPiece.Should().RaisePropertyChangeFor(p => p.IsFixed);
        piece.IsFixed.Should().BeTrue();
    }
}