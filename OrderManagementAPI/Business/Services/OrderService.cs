using OrderManagementAPI.Business.Models;
using OrderManagementAPI.Data.Entities;
using OrderManagementAPI.Data.Repositories;

namespace OrderManagementAPI.Business.Services;

public class OrderService(OrderRepository orderRepository, ProductRepository productRepository)
{
    public async Task<OrderModel?> GetOrderByIdAsync(Guid id)
    {
        var entity = await orderRepository.GetOrderById(id);

        if (entity == null)
            return null;

        return new OrderModel
        {
            Id = entity.Id,
            Products = entity
                .Products.Select(p => new ProductModel
                {
                    Id = p.Id,
                    DisplayName = p.Name,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    Discount =
                        p.Discount == null
                            ? null
                            : new DiscountModel
                            {
                                Id = p.Discount.Id,
                                Percent = p.Discount.Percent,
                                MinimumQuantity = p.Discount.MinimumQuantity,
                            },
                    TotalPrice = p.TotalPrice,
                })
                .ToList()
        };
    }

    public async Task<List<OrderModel>> GetAllOrdersAsync()
    {
        var entities = await orderRepository.GetOrdersAsync();

        return entities
            .Select(o => new OrderModel
            {
                Id = o.Id,
                Products = o
                    .Products.Select(p => new ProductModel
                    {
                        Id = p.Id,
                        DisplayName = p.Name,
                        Price = p.Price,
                        Quantity = p.Quantity,
                        Discount =
                            p.Discount == null
                                ? null
                                : new DiscountModel
                                {
                                    Id = p.Discount.Id,
                                    Percent = p.Discount.Percent,
                                    MinimumQuantity = p.Discount.MinimumQuantity,
                                },
                        TotalPrice = p.TotalPrice,
                    })
                    .ToList()
            })
            .ToList();
    }

    public async Task<List<OrderModel>> GetOrdersByProductIdAsync(Guid productId)
    {
        var entities = await orderRepository.GetOrdersByProductIdAsync(productId);

        return entities
            .Select(o => new OrderModel
            {
                Id = o.Id,
                Products = o
                    .Products.Select(p => new ProductModel
                    {
                        Id = p.Id,
                        DisplayName = p.Name,
                        Price = p.Price,
                        Quantity = p.Quantity,
                        Discount =
                            p.Discount == null
                                ? null
                                : new DiscountModel
                                {
                                    Id = p.Discount.Id,
                                    Percent = p.Discount.Percent,
                                    MinimumQuantity = p.Discount.MinimumQuantity,
                                },
                        TotalPrice = p.TotalPrice,
                    })
                    .ToList()
            })
            .ToList();
    }

    public async Task<OrderModel> CreateOrderAsync(ProductModel productModel)
    {
        var newOrder = new Order { Products = [], CreatedAt = DateTime.Now, };

        var product = new Product
        {
            Id = productModel.Id,
            Name = productModel.DisplayName,
            Price = productModel.Price,
            Quantity = productModel.Quantity,
            Discount =
                productModel.Discount == null
                    ? null
                    : new Discount
                    {
                        Id = productModel.Discount.Id,
                        Percent = productModel.Discount.Percent,
                        MinimumQuantity = productModel.Discount.MinimumQuantity,
                    },
            IsDiscounted = productModel.Discount != null,
            TotalPrice = productModel.TotalPrice,
        };

        newOrder.Products.Add(product);

        var entity = await orderRepository.CreateOrderAsync(newOrder);

        return new OrderModel
        {
            Id = entity.Id,
            Products = entity
                .Products.Select(p => new ProductModel
                {
                    Id = p.Id,
                    DisplayName = p.Name,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    Discount =
                        p.Discount == null
                            ? null
                            : new DiscountModel
                            {
                                Id = p.Discount.Id,
                                Percent = p.Discount.Percent,
                                MinimumQuantity = p.Discount.MinimumQuantity,
                            },
                    TotalPrice = p.TotalPrice,
                })
                .ToList()
        };
    }

    public async Task<OrderModel?> AddToOrderAsync(Guid orderId, Guid productId)
    {
        var entity = await orderRepository.GetOrderById(orderId);

        if (entity is null)
            return null;

        var product = await productRepository.GetProductByIdAsync(productId);

        if (product is null)
            return null;

        if (entity.Products.Contains(product))
        {
            var prod = entity.Products.FirstOrDefault(p => p.Id == productId);

            if (prod is null)
                return null;

            if (prod.Quantity is null)
                prod.Quantity = 1;
            else
                prod.Quantity++;

            await productRepository.UpdateProductAsync(prod);
        }

        entity.Products.Add(product);

        await orderRepository.UpdateOrderAsync(entity);

        return new OrderModel
        {
            Id = entity.Id,
            Products = entity
                .Products.Select(p => new ProductModel
                {
                    Id = p.Id,
                    DisplayName = p.Name,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    Discount =
                        p.Discount == null
                            ? null
                            : new DiscountModel
                            {
                                Id = p.Discount.Id,
                                Percent = p.Discount.Percent,
                                MinimumQuantity = p.Discount.MinimumQuantity,
                            },
                    TotalPrice = p.TotalPrice,
                })
                .ToList()
        };
    }

    public async Task<OrderModel> RemoveFromOrderAsync(Guid orderId, Guid productId)
    {
        var entity = await orderRepository.GetOrderById(orderId);

        if (entity is null)
            return null;

        var product = await productRepository.GetProductByIdAsync(productId);

        if (product is null)
            return null;

        if (entity.Products.Contains(product))
        {
            var prod = entity.Products.FirstOrDefault(p => p.Id == productId);

            if (prod is null)
                return null;

            if (prod.Quantity is null || prod.Quantity <= 1)
                entity.Products.Remove(prod);

            prod.Quantity--;

            await productRepository.UpdateProductAsync(prod);
        }

        await orderRepository.UpdateOrderAsync(entity);

        return new OrderModel
        {
            Id = entity.Id,
            Products = entity
                .Products.Select(p => new ProductModel
                {
                    Id = p.Id,
                    DisplayName = p.Name,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    Discount =
                        p.Discount == null
                            ? null
                            : new DiscountModel
                            {
                                Id = p.Discount.Id,
                                Percent = p.Discount.Percent,
                                MinimumQuantity = p.Discount.MinimumQuantity,
                            },
                    TotalPrice = p.TotalPrice,
                })
                .ToList()
        };
    }

    public async Task<bool> DeleteOrderAsync(Guid id)
    {
        return await orderRepository.DeleteOrderByIdAsync(id);
    }
}
