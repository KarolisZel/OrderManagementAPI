namespace OrderManagementAPI.Data.Entities;

public class Discount
{
    public Guid Id { get; set; }
    public int Percent { get; set; }
    public int MinimumQuantity { get; set; } = 1;
}