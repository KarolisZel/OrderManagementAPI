using OrderManagementAPI.Business.Models;
using OrderManagementAPI.Data.Entities;
using OrderManagementAPI.Data.Repositories;

namespace OrderManagementAPI.Business.Services;

public class ProductService(
    ProductRepository productRepository,
    DiscountRepository discountRepository
)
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
        return await productRepository.DeleteProductByIdAsync(id);
    }

    public async Task<bool> AssignDiscountAsync(Guid productId, Guid discountId)
    {
        var product = await productRepository.GetProductByIdAsync(productId);

        if (product is null)
            return false;

        var discount = await discountRepository.GetDiscountByIdAsync(discountId);

        if (discount is null)
            return false;

        product.Discount = discount;
        product.IsDiscounted = true;

        await productRepository.UpdateProductAsync(product);

        return true;
    }

    public async Task<List<ProductModel>> GetAllProductsAsync()
    {
        var entities = await productRepository.GetAllProductsAsync();

        return entities
            .Select(e => new ProductModel
            {
                Id = e.Id,
                DisplayName = e.Name,
                Price = e.Price,
                Discount =
                    e.Discount == null
                        ? null
                        : new DiscountModel
                        {
                            Id = e.Discount.Id,
                            Percent = e.Discount.Percent,
                            MinimumQuantity = e.Discount.MinimumQuantity,
                        }
            })
            .ToList();
    }

    public async Task<List<ProductModel>> GetProductsByNameAsync(string name)
    {
        var entities = await productRepository.GetProductsByNameAsync(name);

        return entities
            .Select(e => new ProductModel
            {
                Id = e.Id,
                DisplayName = e.Name,
                Price = e.Price,
                Discount =
                    e.Discount == null
                        ? null
                        : new DiscountModel
                        {
                            Id = e.Discount.Id,
                            Percent = e.Discount.Percent,
                            MinimumQuantity = e.Discount.MinimumQuantity,
                        }
            })
            .ToList();
    }
}
