using System.Collections.ObjectModel;
using InventoryManagement.Wpf.Models;
using InventoryManagement.Wpf.Services;

namespace InventoryManagement.Wpf.ViewModels;

public sealed class InventoryViewModel : ViewModelBase
{
    private readonly IInventoryRepository _repo;

    public ObservableCollection<Item> Items { get; } = new();

    private string? _searchText;
    public string? SearchText
    {
        get => _searchText;
        set { _searchText = value; Notify(); _ = RefreshAsync(); }
    }

    public RelayCommand RefreshCommand { get; }

    public InventoryViewModel()
    {
        _repo = (IInventoryRepository)App.Services.GetService(typeof(IInventoryRepository))!;
        RefreshCommand = new RelayCommand(() => _ = RefreshAsync());
        _ = RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        try
        {
            var rows = await _repo.SearchItemsAsync(SearchText, CancellationToken.None);
            Items.Clear();
            foreach (var r in rows) Items.Add(r);
        }
        catch
        {
            // TODO: show toast / message box
        }
    }
}
