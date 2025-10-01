using Microsoft.EntityFrameworkCore;
using OrderManagementAPI.Data.Entities;

namespace OrderManagementAPI.Data.Repositories;

public class OrderRepository(AppDbContext context)
{
    public async Task<Order?> GetOrderById(Guid id)
    {
        var query = context.Orders.AsNoTracking();

        var entity = await query
            .Include(o => o.Products)
            .ThenInclude(p => p.Discount)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (entity is null)
            throw new KeyNotFoundException("No order found with id");

        return entity;
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        var query = context.Orders.AsNoTracking();

        var result = await query
            .Include(o => o.Products)
            .ThenInclude(p => p.Discount)
            .ToListAsync();

        if (result.Count < 1)
            throw new KeyNotFoundException("No orders found");

        return result;
    }

    public async Task<List<Order>> GetOrdersByProductIdAsync(Guid productId)
    {
        var query = context.Orders.AsNoTracking();

        var result = await query
            .Include(o => o.Products)
            .ThenInclude(p => p.Discount)
            .Where(o => o.Products.Any(p => p.Id == productId))
            .ToListAsync();

        if (result.Count < 1)
            throw new KeyNotFoundException("No orders found");

        return result;
    }

    public async Task<Order> CreateOrderAsync(Order order)
    {
        context.Orders.Add(order);
        await context.SaveChangesAsync();

        return order;
    }

    public async Task UpdateOrderAsync(Order order)
    {
        context.Orders.Update(order);
        await context.SaveChangesAsync();
    }

    public async Task<bool> DeleteOrderByIdAsync(Guid id)
    {
        var entity = await context.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);

        if (entity is null)
            throw new KeyNotFoundException("No order found with id");

        context.Orders.Remove(entity);
        return await context.SaveChangesAsync() > 0;
    }
}
