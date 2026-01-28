using FluentAssertions;
using GeometryPuzzle.Avalonia.App.Enums;
using GeometryPuzzle.Avalonia.App.Models;
using Xunit;

namespace GeometryPuzzle.Avalonia.Tests.Models;

public class ShapeContainerTests
{
    [Fact]
    public void Constructor_ShouldInitializePropertiesCorrectly()
    {
        // Arrange & Act
        var container = new ShapeContainer
        {
            ShapeType = ShapeType.Circle,
            X = 50,
            Y = 100
        };

        // Assert
        container.ShapeType.Should().Be(ShapeType.Circle);
        container.X.Should().Be(50);
        container.Y.Should().Be(100);
    }

    [Fact]
    public void DefaultDimensions_ShouldBeValid()
    {
        // Arrange & Act
        var container = new ShapeContainer();

        // Assert
        container.Width.Should().BeGreaterThan(0);
        container.Height.Should().BeGreaterThan(0);
        container.Width.Should().Be(120);
        container.Height.Should().Be(120);
    }
}