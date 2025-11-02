using Lab6TestTask.Data;
using Lab6TestTask.Models;
using Lab6TestTask.Services.Interfaces;
using Lab6TestTask.Enums;
using Microsoft.EntityFrameworkCore;

namespace Lab6TestTask.Services.Implementations;

/// <summary>
/// ProductService.
/// Implement methods here.
/// </summary>
public class ProductService : IProductService
{
    private readonly ApplicationDbContext _dbContext;

    public ProductService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Product> GetProductAsync()
    {
        var maxPriceOrder = await _dbContext.Products
            .Where(x => x.Status == ProductStatus.Reserved)
            .OrderByDescending(x => x.Price)
            .FirstOrDefaultAsync() 
            ?? throw new Exception("Order not found");
        
        return maxPriceOrder;
    }

    public async Task<IEnumerable<Product>> GetProductsAsync()
    {
        var products = await _dbContext.Products
            .Where(x => x.ReceivedDate.Year == 2025 && x.Quantity > 1000)
            .ToListAsync();


        return products;
    }
}
