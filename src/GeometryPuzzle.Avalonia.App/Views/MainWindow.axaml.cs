using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using GeometryPuzzle.Avalonia.App.Enums;
using GeometryPuzzle.Avalonia.App.ViewModels;
using System.Linq;

namespace GeometryPuzzle.Avalonia.App.Views;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new MainWindowViewModel();
        DrawScene();
        Focus();
        
        foreach (var piece in _vm.Pieces)
        {
            piece.PropertyChanged += (_, _) => 
            {
                DrawScene();
                CheckGameOver();
            };
        }
    }

    private void CheckGameOver()
    {
        if (_vm.Pieces.All(p => p.IsFixed))
        {
            GameOverText.IsVisible = true;
        }
    }

    private void DrawScene()
    {
        GameCanvas.Children.Clear();

        // Contenedores
        foreach (var c in _vm.Containers)
        {
            var border = new Border
            {
                Width = c.Width,
                Height = c.Height,
                BorderThickness = new Thickness(3),
                BorderBrush = Brushes.Black, // Dark outline
                Background = GetContainerColor(c.ShapeType)
            };
            
            // Icon inside container
            Shape icon = c.ShapeType switch
            {
                ShapeType.Circle => new Ellipse { Width = 40, Height = 40, Fill = Brushes.White },
                ShapeType.Square => new Rectangle { Width = 40, Height = 40, Fill = Brushes.White },
                ShapeType.Triangle => new Polygon 
                { 
                    Points = new System.Collections.Generic.List<Point> { new Point(20, 0), new Point(40, 40), new Point(0, 40) },
                    Fill = Brushes.White,
                    Width = 40, Height = 40, Stretch = Stretch.Fill
                },
                _ => new Rectangle()
            };
            
            icon.HorizontalAlignment = HorizontalAlignment.Center;
            icon.VerticalAlignment = VerticalAlignment.Center;
            
            border.Child = icon;

            Canvas.SetLeft(border, c.X);
            Canvas.SetTop(border, c.Y);

            GameCanvas.Children.Add(border);
        }

        // Piezas
        foreach (var p in _vm.Pieces)
        {
            Shape shape;
            switch (p.ShapeType)
            {
                case ShapeType.Circle:
                    shape = new Ellipse { Width = p.Size, Height = p.Size };
                    break;
                case ShapeType.Square:
                    shape = new Rectangle { Width = p.Size, Height = p.Size };
                    break;
                case ShapeType.Triangle:
                    shape = new Polygon
                    {
                        Points = new System.Collections.Generic.List<Point>
                        {
                            new Point(p.Size / 2, 0),
                            new Point(p.Size, p.Size),
                            new Point(0, p.Size)
                        },
                        Width = p.Size,
                        Height = p.Size,
                        Stretch = Stretch.Fill
                    };
                    break;
                default:
                    shape = new Ellipse { Width = p.Size, Height = p.Size };
                    break;
            }

            shape.Fill = GetPieceColor(p.ShapeType, p.IsFixed);
            shape.Stroke = p.IsSelected ? Brushes.Black : Brushes.DarkGray; // Selection or outline
            shape.StrokeThickness = p.IsSelected ? 3 : 1;

            // Mouse interaction
            shape.PointerPressed += (_, _) =>
            {
                _vm.SelectPiece(p);
            };

            Canvas.SetLeft(shape, p.X);
            Canvas.SetTop(shape, p.Y);

            GameCanvas.Children.Add(shape);
        }
    }

    private IBrush GetContainerColor(ShapeType type)
    {
        // Brown, Light Green, Light Blue as requested
        return type switch
        {
            ShapeType.Triangle => Brush.Parse("#8B4513"), // Brown
            ShapeType.Circle => Brush.Parse("#90EE90"),   // Light Green
            ShapeType.Square => Brush.Parse("#ADD8E6"),   // Light Blue
            _ => Brushes.Gray
        };
    }

    private IBrush GetPieceColor(ShapeType type, bool isFixed)
    {
        if (isFixed) return Brushes.Gray; // Or keep original color? Request said "simple flat color".

        // Green circles, Orange triangles, Light blue squares
        return type switch
        {
            ShapeType.Circle => Brushes.Green,
            ShapeType.Triangle => Brushes.Orange,
            ShapeType.Square => Brushes.LightBlue,
            _ => Brushes.Black
        };
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Right: _vm.MoveSelectedPiece(10, 0); break;
            case Key.Left:  _vm.MoveSelectedPiece(-10, 0); break;
            case Key.Up:    _vm.MoveSelectedPiece(0, -10); break;
            case Key.Down:  _vm.MoveSelectedPiece(0, 10); break;
            case Key.Tab:   _vm.SelectNextPiece(); break;
            case Key.Space:
            case Key.Enter: _vm.TryDropPiece(); break;
        }
    }
}