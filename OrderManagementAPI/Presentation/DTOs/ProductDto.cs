namespace OrderManagementAPI.Presentation.DTOs;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int? Quantity { get; set; }
    public DiscountDto? Discount { get; set; }
    public decimal TotalPrice { get; set; }
}
