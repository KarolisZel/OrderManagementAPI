using Microsoft.AspNetCore.Mvc;
using OrderManagementAPI.Business.Services;
using OrderManagementAPI.Presentation.DTOs;

namespace OrderManagementAPI.Presentation.Controllers;

[ApiController]
[Route("[controller]")]
public class OrderController(OrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<GetOrderDto>>> GetOrders()
    {
        var entities = await orderService.GetAllOrdersAsync();

        if (entities.Count < 1)
            return NotFound();

        var result = entities
            .Select(o => new GetOrderDto
            {
                Products = o
                    .Products.Select(p => new GetProductDto
                    {
                        Id = p.Id,
                        Name = p.DisplayName,
                        Price = p.Price,
                        Quantity = p.Quantity,
                        Discount =
                            p.Discount == null
                                ? null
                                : new GetDiscountDto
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

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetOrderDto>> GetOrderById(Guid id)
    {
        var entity = await orderService.GetOrderByIdAsync(id);

        if (entity == null)
            return NotFound();

        return new GetOrderDto
        {
            Products = entity
                .Products.Select(p => new GetProductDto
                {
                    Id = p.Id,
                    Name = p.DisplayName,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    Discount =
                        p.Discount == null
                            ? null
                            : new GetDiscountDto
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

    [HttpGet("product/{productId:guid}")]
    public async Task<ActionResult<List<GetOrderDto>>> GetOrdersByProductId(Guid productId)
    {
        var entities = await orderService.GetOrdersByProductIdAsync(productId);

        if (entities.Count < 1)
            return NotFound();

        var result = entities
            .Select(o => new GetOrderDto
            {
                Products = o
                    .Products.Select(p => new GetProductDto
                    {
                        Id = p.Id,
                        Name = p.DisplayName,
                        Price = p.Price,
                        Quantity = p.Quantity,
                        Discount =
                            p.Discount == null
                                ? null
                                : new GetDiscountDto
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

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<bool>> DeleteOrder(Guid id)
    {
        return await orderService.DeleteOrderAsync(id);
    }
}
