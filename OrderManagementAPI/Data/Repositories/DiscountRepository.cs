using Microsoft.EntityFrameworkCore;
using OrderManagementAPI.Data.Entities;

namespace OrderManagementAPI.Data.Repositories;

public class DiscountRepository(AppDbContext context)
{
    public async Task<Discount?> GetDiscountByIdAsync(Guid id)
    {
        var query = context.Discounts.AsNoTracking();

        var result = await query.FirstOrDefaultAsync(x => x.Id == id);

        if (result is null)
            throw new KeyNotFoundException("No discount found with id");

        return result;
    }

    public async Task<Discount> CreateDiscountAsync(Discount discount)
    {
        context.Discounts.Add(discount);
        await context.SaveChangesAsync();

        return discount;
    }

    public async Task<bool> DeleteDiscountAsync(Guid id)
    {
        var entity = await context.Discounts.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);

        if (entity is null)
            throw new KeyNotFoundException("No discount found with id");

        context.Discounts.Remove(entity);
        return await context.SaveChangesAsync() > 0;
    }
}
