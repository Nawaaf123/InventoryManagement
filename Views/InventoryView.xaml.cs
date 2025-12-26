using System.Windows.Controls;
using InventoryManagement.Wpf.ViewModels;

namespace InventoryManagement.Wpf.Views;

public partial class InventoryView : UserControl
{
    public InventoryView()
    {
        InitializeComponent();
        DataContext = (InventoryViewModel)App.Services.GetService(typeof(InventoryViewModel))!;
    }
}
