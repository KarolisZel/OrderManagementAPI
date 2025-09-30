namespace OrderManagementAPI.Business.Models;

public class DiscountModel
{
    public Guid Id { get; set; }
    public int Percent { get; set; }
    public int MinimumQuantity { get; set; } = 1;
}
