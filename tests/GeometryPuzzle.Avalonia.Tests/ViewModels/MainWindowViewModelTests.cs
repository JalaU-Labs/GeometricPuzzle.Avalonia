using System.Linq;
using Avalonia.Media;
using FluentAssertions;
using GeometryPuzzle.Avalonia.App.Enums;
using GeometryPuzzle.Avalonia.App.Models;
using GeometryPuzzle.Avalonia.App.ViewModels;
using Xunit;

namespace GeometryPuzzle.Avalonia.Tests.ViewModels;

public class MainWindowViewModelTests
{
    [Fact]
    public void Constructor_ShouldInitializePiecesAndContainers()
    {
        // Arrange & Act
        var viewModel = new MainWindowViewModel();

        // Assert
        viewModel.Pieces.Should().HaveCount(10);
        viewModel.Containers.Should().HaveCount(3);
        
        viewModel.Containers.Should().Contain(c => c.ShapeType == ShapeType.Circle);
        viewModel.Containers.Should().Contain(c => c.ShapeType == ShapeType.Square);
        viewModel.Containers.Should().Contain(c => c.ShapeType == ShapeType.Triangle);
    }

    [Fact]
    public void SelectNextPiece_ShouldChangeSelection()
    {
        // Arrange
        var viewModel = new MainWindowViewModel();
        var initialSelectedPiece = viewModel.Pieces.FirstOrDefault(p => p.IsSelected);
        
        // Act
        viewModel.SelectNextPiece();
        var newSelectedPiece = viewModel.Pieces.FirstOrDefault(p => p.IsSelected);

        // Assert
        initialSelectedPiece.Should().NotBeNull();
        newSelectedPiece.Should().NotBeNull();
        newSelectedPiece.Should().NotBe(initialSelectedPiece);
    }

    [Fact]
    public void MoveSelectedPiece_ShouldUpdateCoordinates()
    {
        // Arrange
        var viewModel = new MainWindowViewModel();
        var selectedPiece = viewModel.Pieces.First(p => p.IsSelected);
        double initialX = selectedPiece.X;
        double initialY = selectedPiece.Y;

        // Act
        viewModel.MoveSelectedPiece(10, 20);

        // Assert
        selectedPiece.X.Should().Be(initialX + 10);
        selectedPiece.Y.Should().Be(initialY + 20);
    }

    [Fact]
    public void MoveSelectedPiece_ShouldNotMoveFixedPiece()
    {
        // Arrange
        var viewModel = new MainWindowViewModel();
        var selectedPiece = viewModel.Pieces.First(p => p.IsSelected);
        selectedPiece.IsFixed = true;
        double initialX = selectedPiece.X;
        double initialY = selectedPiece.Y;

        // Act
        viewModel.MoveSelectedPiece(10, 10);

        // Assert
        selectedPiece.X.Should().Be(initialX);
        selectedPiece.Y.Should().Be(initialY);
    }
    
    [Fact]
    public void TryDropPiece_ShouldFixPiece_WhenInsideCorrectContainer()
    {
        // Arrange
        var viewModel = new MainWindowViewModel();
        var selectedPiece = viewModel.Pieces.First(p => p.IsSelected);
        var targetContainer = viewModel.Containers.First(c => c.ShapeType == selectedPiece.ShapeType);

        // Move piece inside container
        selectedPiece.X = targetContainer.X + 10;
        selectedPiece.Y = targetContainer.Y + 10;

        // Act
        viewModel.TryDropPiece();

        // Assert
        selectedPiece.IsFixed.Should().BeTrue();
        selectedPiece.IsSelected.Should().BeFalse();
        selectedPiece.Color.Should().Be(Brushes.Green);
    }
}