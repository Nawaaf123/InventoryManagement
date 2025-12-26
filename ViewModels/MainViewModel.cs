using System.Windows.Controls;
using InventoryManagement.Wpf.Views;

namespace InventoryManagement.Wpf.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private object? _currentView;
    public object? CurrentView
    {
        get => _currentView;
        set { _currentView = value; Notify(); }
    }

    public RelayCommand NavigateInventoryCommand { get; }

    public MainViewModel()
    {
        NavigateInventoryCommand = new RelayCommand(() => CurrentView = new InventoryView());
        // Default view
        CurrentView = new InventoryView();
    }
}
