using System;
using System.Globalization;
using FluentAssertions;
using GeometryPuzzle.Avalonia.App.Converters;
using Xunit;

namespace GeometryPuzzle.Avalonia.Tests.Converters;

public class BoolToStrokeThicknessConverterTests
{
    [Fact]
    public void Convert_ShouldReturnThree_WhenValueIsTrue()
    {
        // Arrange
        var converter = new BoolToStrokeThicknessConverter();

        // Act
        var result = converter.Convert(true, typeof(double), null, CultureInfo.InvariantCulture);

        // Assert
        result.Should().Be(3.0);
    }

    [Fact]
    public void Convert_ShouldReturnZero_WhenValueIsFalse()
    {
        // Arrange
        var converter = new BoolToStrokeThicknessConverter();

        // Act
        var result = converter.Convert(false, typeof(double), null, CultureInfo.InvariantCulture);

        // Assert
        result.Should().Be(0.0);
    }

    [Fact]
    public void Convert_ShouldReturnZero_WhenValueIsNotBool()
    {
        // Arrange
        var converter = new BoolToStrokeThicknessConverter();

        // Act
        var result = converter.Convert("invalid", typeof(double), null, CultureInfo.InvariantCulture);

        // Assert
        result.Should().Be(0.0);
    }

    [Fact]
    public void ConvertBack_ShouldThrowNotSupportedException()
    {
        // Arrange
        var converter = new BoolToStrokeThicknessConverter();

        // Act
        Action act = () => converter.ConvertBack(3.0, typeof(bool), null, CultureInfo.InvariantCulture);

        // Assert
        act.Should().Throw<NotSupportedException>();
    }
}