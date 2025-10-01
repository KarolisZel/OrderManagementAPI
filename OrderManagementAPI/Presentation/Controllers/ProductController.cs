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

    [HttpPost("create")]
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

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<bool>> DeleteProduct(Guid id)
    {
        return await productService.DeleteProductAsync(id);
    }

    [HttpPut("{productId:guid}/assign-discount/{discountId:guid}")]
    public async Task<IActionResult> AssignDiscount(Guid productId, Guid discountId)
    {
        var success = await productService.AssignDiscountAsync(productId, discountId);

        return success ? NoContent() : NotFound(new { message = "Product or Discount not found" });
    }

    [HttpGet]
    public async Task<ActionResult<List<GetProductDto>>> GetAllProducts()
    {
        var entities = await productService.GetAllProductsAsync();

        if (entities.Count < 1)
            return NotFound();

        var result = entities
            .Select(p => new GetProductDto
            {
                Id = p.Id,
                Name = p.DisplayName,
                Price = p.Price,
                Discount =
                    p.Discount == null
                        ? null
                        : new GetDiscountDto
                        {
                            Id = p.Discount.Id,
                            Percent = p.Discount.Percent,
                            MinimumQuantity = p.Discount.MinimumQuantity,
                        }
            })
            .ToList();

        return Ok(result);
    }

    [HttpGet("{name:required}")]
    public async Task<ActionResult<List<GetProductDto>>> GetAllProductsByName(string name)
    {
        var entities = await productService.GetProductsByNameAsync(name);

        if (entities.Count < 1)
            return NotFound();

        var result = entities
            .Select(p => new GetProductDto
            {
                Id = p.Id,
                Name = p.DisplayName,
                Price = p.Price,
                Discount =
                    p.Discount == null
                        ? null
                        : new GetDiscountDto
                        {
                            Id = p.Discount.Id,
                            Percent = p.Discount.Percent,
                            MinimumQuantity = p.Discount.MinimumQuantity,
                        }
            })
            .ToList();

        return Ok(result);
    }
}
