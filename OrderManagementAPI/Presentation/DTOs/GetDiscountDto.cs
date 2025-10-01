namespace OrderManagementAPI.Presentation.DTOs;

public class GetDiscountDto
{
    public Guid Id { get; set; }
    public int Percent { get; set; }
    public int MinimumQuantity { get; set; }
}
