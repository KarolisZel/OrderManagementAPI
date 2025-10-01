namespace OrderManagementAPI.Presentation.DTOs;

public class CreateDiscountDto
{
    public int Percent { get; set; }
    public int MinimumQuantity { get; set; } = 1;
}
