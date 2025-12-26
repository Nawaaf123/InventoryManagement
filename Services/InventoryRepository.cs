using Dapper;
using InventoryManagement.Wpf.Models;
using InventoryManagement.Wpf.Data;

namespace InventoryManagement.Wpf.Services;

public interface IInventoryRepository
{
    Task<IReadOnlyList<Item>> SearchItemsAsync(string? searchText, CancellationToken ct);
}

public sealed class InventoryRepository : IInventoryRepository
{
    private readonly ISqlConnectionFactory _factory;
    public InventoryRepository(ISqlConnectionFactory factory) => _factory = factory;

    public async Task<IReadOnlyList<Item>> SearchItemsAsync(string? searchText, CancellationToken ct)
    {
        const string sql = @"
SELECT TOP (200) ItemId, Name, SKU, MinStock, Price, LastUpdatedUtc
FROM dbo.Items
WHERE IsActive = 1
  AND (@q IS NULL OR @q = '' OR Name LIKE '%' + @q + '%' OR SKU LIKE '%' + @q + '%')
ORDER BY Name;";

        using var conn = _factory.Create();
        var rows = await conn.QueryAsync<Item>(new CommandDefinition(
            sql, new { q = searchText }, cancellationToken: ct));
        return rows.ToList();
    }
}
