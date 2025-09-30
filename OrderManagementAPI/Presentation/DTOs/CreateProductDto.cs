namespace OrderManagementAPI.Presentation.DTOs;

public class CreateProductDto
{
    public string DisplayName { get; set; }
    public decimal Price { get; set; }
    public DiscountDto? Discount { get; set; }
}
