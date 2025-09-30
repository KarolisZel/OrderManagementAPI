namespace OrderManagementAPI.Presentation.DTOs;

public class OrderDto
{
    public Guid Id { get; set; }
    public List<ProductDto> Products { get; set; } = [];
}
