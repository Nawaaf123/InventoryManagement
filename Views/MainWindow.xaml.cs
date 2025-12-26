using System.Windows;
using InventoryManagement.Wpf.ViewModels;

namespace InventoryManagement.Wpf.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Use DI-created VM so it has dependencies.
        DataContext = (MainViewModel)App.Services.GetService(typeof(MainViewModel))!;
    }
}
