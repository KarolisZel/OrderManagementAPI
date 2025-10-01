namespace OrderManagementAPI.Presentation.DTOs;

public class GetProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public GetDiscountDto? Discount { get; set; }
}
