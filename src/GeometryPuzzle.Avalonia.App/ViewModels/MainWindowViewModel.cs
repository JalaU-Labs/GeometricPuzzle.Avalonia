namespace GeometryPuzzle.Avalonia.App.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private string _title = "Geometric Puzzle";

    public string Title
    {
        get => _title;
        set
        {
            _title = value;
            OnPropertyChanged();
        }
    }
}
