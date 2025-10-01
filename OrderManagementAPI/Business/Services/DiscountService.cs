using OrderManagementAPI.Business.Models;
using OrderManagementAPI.Data.Entities;
using OrderManagementAPI.Data.Repositories;

namespace OrderManagementAPI.Business.Services;

public class DiscountService(DiscountRepository discountRepository)
{
    public async Task<DiscountModel> CreateDiscountAsync(int percent, int? minimumQuantity)
    {
        var entity = new Discount { Percent = percent, MinimumQuantity = minimumQuantity ?? 1 };

        var saved = await discountRepository.CreateDiscountAsync(entity);

        return new DiscountModel
        {
            Id = saved.Id,
            Percent = saved.Percent,
            MinimumQuantity = saved.MinimumQuantity,
        };
    }

    public async Task<DiscountModel?> GetDiscountByIdAsync(Guid id)
    {
        var entity = await discountRepository.GetDiscountByIdAsync(id);

        if (entity is null)
            return null;

        return new DiscountModel
        {
            Id = entity.Id,
            Percent = entity.Percent,
            MinimumQuantity = entity.MinimumQuantity,
        };
    }

    public async Task<bool> DeleteDiscountAsync(Guid id)
    {
        return await discountRepository.DeleteDiscountAsync(id);
    }
}
