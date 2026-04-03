using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Services;

public class ProductServiceImpl : IProductService
{
    private readonly ProductDbContext _context;
    private readonly ILogger<ProductServiceImpl> _logger;

    public ProductServiceImpl(ProductDbContext context, ILogger<ProductServiceImpl> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        _logger.LogInformation("Retrieving all products");
        return await _context.Products.OrderByDescending(p => p.CreatedAt).ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("Retrieving product with ID: {ProductId}", id);
        return await _context.Products.FindAsync(id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        product.Id = Guid.NewGuid();
        product.CreatedAt = DateTime.UtcNow;

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created product with ID: {ProductId}", product.Id);
        return product;
    }

    public async Task<Product?> UpdateAsync(Guid id, Product product)
    {
        var existing = await _context.Products.FindAsync(id);
        if (existing is null)
        {
            _logger.LogWarning("Product with ID {ProductId} not found for update", id);
            return null;
        }

        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.StockQuantity = product.StockQuantity;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated product with ID: {ProductId}", id);
        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            _logger.LogWarning("Product with ID {ProductId} not found for deletion", id);
            return false;
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted product with ID: {ProductId}", id);
        return true;
    }
}
