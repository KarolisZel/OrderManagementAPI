using Microsoft.AspNetCore.Mvc;
using OrderManagementAPI.Business.Services;
using OrderManagementAPI.Presentation.DTOs;

namespace OrderManagementAPI.Presentation.Controllers;

[ApiController]
[Route("[controller]")]
public class DiscountController(DiscountService discountService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetDiscountDto>> GetDiscountById(Guid id)
    {
        var entity = await discountService.GetDiscountByIdAsync(id);

        if (entity is null)
            return NotFound();

        return Ok(
            new GetDiscountDto
            {
                Id = entity.Id,
                Percent = entity.Percent,
                MinimumQuantity = entity.MinimumQuantity,
            }
        );
    }

    [HttpPost("Create")]
    public async Task<ActionResult<DiscountDto>> CreateDiscount(CreateDiscountDto dto)
    {
        var entity = await discountService.CreateDiscountAsync(dto.Percent, dto.MinimumQuantity);

        var result = new DiscountDto
        {
            Id = entity.Id,
            Percent = entity.Percent,
            MinimumQuantity = entity.MinimumQuantity,
        };

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<bool>> DeleteDiscount(Guid id)
    {
        return await discountService.DeleteDiscountAsync(id);
    }
}
