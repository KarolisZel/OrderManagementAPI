using Microsoft.EntityFrameworkCore;
using OrderManagementAPI.Data.Entities;

namespace OrderManagementAPI.Data.Repositories;

public class ProductRepository(AppDbContext context)
{
    public async Task<Product?> GetProductByIdAsync(Guid id)
    {
        var query = context.Products.AsNoTracking();

        var entity = await query.Include(p => p.Discount).FirstOrDefaultAsync(p => p.Id == id);

        if (entity is null)
            throw new KeyNotFoundException("No product found with id");

        return entity;
    }

    // public async Task<Product?> GetProductByNameAsync(string name)
    // {
    //     var query = context.Products.AsNoTracking();
    //     var entity = await query.Include(p => p.Discount).FirstOrDefaultAsync(p => p.Name == name);
    //
    //     if (entity is null)
    //         throw new KeyNotFoundException("No product found with name");
    //
    //     return entity;
    // }

    public async Task<Product> CreateProductAsync(Product product)
    {
        context.Products.Add(product);
        await context.SaveChangesAsync();

        return product;
    }

    public async Task<bool> DeleteProductByIdAsync(Guid id)
    {
        var entity = await context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        if (entity is null)
            throw new KeyNotFoundException("No product found with id");

        context.Products.Remove(entity);
        return await context.SaveChangesAsync() > 0;
    }

    public async Task UpdateProductAsync(Product product)
    {
        context.Products.Update(product);
        await context.SaveChangesAsync();
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        var query = context.Products.AsNoTracking();

        var result = await query.Include(p => p.Discount).ToListAsync();

        if (result.Count < 1)
            throw new KeyNotFoundException("No products found");

        return result;
    }

    public async Task<List<Product>> GetProductsByNameAsync(string name)
    {
        var query = context.Products.AsNoTracking();

        var result = await query
            .Include(p => p.Discount)
            .Where(p => p.Name.Contains(name))
            .ToListAsync();

        if (result.Count < 1)
            throw new KeyNotFoundException("No products found");

        return result;
    }
}
