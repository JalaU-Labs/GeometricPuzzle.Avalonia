using Avalonia.Controls;
using Avalonia.Input;
using GeometryPuzzle.Avalonia.App.ViewModels;

namespace GeometryPuzzle.Avalonia.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }

    private MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext!;

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Right:
                ViewModel.MoveSelectedPiece(10, 0);
                break;
            case Key.Left:
                ViewModel.MoveSelectedPiece(-10, 0);
                break;
            case Key.Up:
                ViewModel.MoveSelectedPiece(0, -10);
                break;
            case Key.Down:
                ViewModel.MoveSelectedPiece(0, 10);
                break;
            case Key.Tab:
                ViewModel.SelectNextPiece();
                break;
        }
    }
}