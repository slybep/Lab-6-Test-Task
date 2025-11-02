using Lab6TestTask.Data;
using Lab6TestTask.Models;
using Lab6TestTask.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Lab6TestTask.Enums;

namespace Lab6TestTask.Services.Implementations;

/// <summary>
/// WarehouseService.
/// Implement methods here.
/// </summary>
public class WarehouseService : IWarehouseService
{
    private readonly ApplicationDbContext _dbContext;

    public WarehouseService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<Warehouse> GetWarehouseAsync()
    {
        var warehouseWithHighestValue = await _dbContext.Warehouses
        .Select(warehouse => new
        {
            Warehouse = warehouse,
            TotalOrderValue = warehouse.Products
            .Where(order => order.Status == ProductStatus.ReadyForDistribution)
            .Sum(order => order.Price)
        })
        .OrderByDescending(x => x.TotalOrderValue)
        .FirstOrDefaultAsync();

        return warehouseWithHighestValue?.Warehouse;
    }

    public async Task<IEnumerable<Warehouse>> GetWarehousesAsync()
    {
        var warehouseInDate = await _dbContext.Warehouses.Where(x => x.Products
        .Any(x => x.ReceivedDate >= new DateTime(2025, 4, 1) 
        && x.ReceivedDate < new DateTime(2025, 7, 1)))
            .ToListAsync();

        return warehouseInDate; 
    }
}
