using OrderManagementAPI.Business.Models;
using OrderManagementAPI.Data.Entities;
using OrderManagementAPI.Data.Repositories;

namespace OrderManagementAPI.Business.Services;

public class ProductService(ProductRepository productRepository)
{
    public async Task<ProductModel> CreateProductAsync(string name, decimal price)
    {
        var entity = new Product
        {
            Name = name,
            Price = price,
            CreatedAt = DateTime.Now
        };

        var saved = await productRepository.CreateProductAsync(entity);

        return new ProductModel
        {
            Id = saved.Id,
            DisplayName = saved.Name,
            Price = saved.Price,
        };
    }

    public async Task<ProductModel?> GetProductByIdAsync(Guid id)
    {
        var entity = await productRepository.GetProductByIdAsync(id);

        if (entity is null)
            return null;

        return new ProductModel
        {
            Id = entity.Id,
            DisplayName = entity.Name,
            Price = entity.Price,
            Discount =
                entity.Discount == null
                    ? null
                    : new DiscountModel
                    {
                        Id = entity.Discount.Id,
                        Percent = entity.Discount.Percent,
                        MinimumQuantity = entity.Discount.MinimumQuantity,
                    }
        };
    }

    public async Task<bool> DeleteProductAsync(Guid id)
    {
        return await productRepository.DeleteProductAsync(id);
    }
}
