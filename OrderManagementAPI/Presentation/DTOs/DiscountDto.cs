namespace OrderManagementAPI.Presentation.DTOs;

public class DiscountDto
{
    public Guid Id { get; set; }
    public int Percent { get; set; }
    public int MinimumQuantity { get; set; } = 1;
}
