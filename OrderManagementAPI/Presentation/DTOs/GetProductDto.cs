namespace OrderManagementAPI.Presentation.DTOs;

public class GetProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int? Quantity { get; set; }
    public GetDiscountDto? Discount { get; set; }
    public decimal TotalPrice { get; set; }
}
