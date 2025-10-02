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

    public async Task<OrderModel> CreateOrderAsync(Guid productId)
    {
        var newOrder = new Order { Products = [], CreatedAt = DateTime.Now, };

        var product = await productRepository.GetProductByIdAsync(productId);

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

    public async Task<OrderModel?> AddProductToOrderAsync(Guid orderId, Guid productId)
    {
        var entity = await orderRepository.GetOrderById(orderId);

        if (entity is null)
            return null;

        var product = await productRepository.GetProductByIdAsync(productId);

        if (product is null)
            return null;

        var orderProduct = entity.Products.FirstOrDefault(p => p.Id == productId);

        if (orderProduct is not null)
        {
            orderProduct.Quantity++;

            if (
                orderProduct.Discount != null
                && orderProduct.Quantity >= orderProduct.Discount.MinimumQuantity
            )
            {
                var discountMultiplier = 1 - (orderProduct.Discount.Percent / 100m);
                orderProduct.TotalPrice =
                    orderProduct.Price * orderProduct.Quantity * discountMultiplier;
            }
            else
            {
                orderProduct.TotalPrice = orderProduct.Price * orderProduct.Quantity;
            }
        }
        else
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

    public async Task<OrderModel?> RemoveProductFromOrderAsync(Guid orderId, Guid productId)
    {
        var entity = await orderRepository.GetOrderById(orderId);

        if (entity is null)
            return null;

        var orderProduct = entity.Products.FirstOrDefault(p => p.Id == productId);

        if (orderProduct is not null)
        {
            if (orderProduct.Quantity > 1)
            {
                orderProduct.Quantity--;

                if (
                    orderProduct.Discount != null
                    && orderProduct.Quantity >= orderProduct.Discount.MinimumQuantity
                )
                {
                    var discountMultiplier = 1 - (orderProduct.Discount.Percent / 100m);
                    orderProduct.TotalPrice =
                        orderProduct.Price * orderProduct.Quantity * discountMultiplier;
                }
                else
                {
                    orderProduct.TotalPrice = orderProduct.Price * orderProduct.Quantity;
                }
            }
            else
                entity.Products.Remove(orderProduct);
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

    public async Task<OrderInvoiceModel?> GenerateOrderInvoiceAsync(Guid orderId)
    {
        var order = await orderRepository.GetOrderById(orderId);
        if (order is null)
            return null;

        var orderTotalPrice = order.Products.Select(p => p.TotalPrice).Sum();

        return new OrderInvoiceModel
        {
            Order = new OrderModel
            {
                Id = order.Id,
                Products = order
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
                    .ToList(),
            },
            OrderPrice = orderTotalPrice,
        };
    }
}
