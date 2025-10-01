using Microsoft.AspNetCore.Mvc;
using OrderManagementAPI.Business.Models;
using OrderManagementAPI.Business.Services;
using OrderManagementAPI.Presentation.DTOs;

namespace OrderManagementAPI.Presentation.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController(ProductService productService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetProductDto>> GetProductById(Guid id)
    {
        var entity = await productService.GetProductByIdAsync(id);

        if (entity is null)
            return NotFound();

        return Ok(
            new GetProductDto
            {
                Id = entity.Id,
                Name = entity.DisplayName,
                Price = entity.Price,
                Discount =
                    entity.Discount == null
                        ? null
                        : new GetDiscountDto
                        {
                            Id = entity.Discount.Id,
                            Percent = entity.Discount.Percent,
                            MinimumQuantity = entity.Discount.MinimumQuantity,
                        }
            }
        );
    }

    [HttpPost("Create")]
    public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto dto)
    {
        var entity = await productService.CreateProductAsync(dto.DisplayName, dto.Price);

        var result = new ProductDto
        {
            Id = entity.Id,
            Name = entity.DisplayName,
            Price = entity.Price,
            Discount =
                entity.Discount == null
                    ? null
                    : new DiscountDto
                    {
                        Id = entity.Discount.Id,
                        Percent = entity.Discount.Percent,
                        MinimumQuantity = entity.Discount.MinimumQuantity,
                    }
        };

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> DeleteProduct(Guid id)
    {
        return await productService.DeleteProductAsync(id);
    }
}
