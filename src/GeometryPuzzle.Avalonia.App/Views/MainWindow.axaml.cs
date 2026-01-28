using Avalonia.Controls;
using GeometryPuzzle.Avalonia.App.ViewModels;

namespace GeometryPuzzle.Avalonia.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
