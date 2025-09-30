namespace OrderManagementAPI.Data.Entities;

public class Order
{
    public Guid Id { get; set; }
    public List<Product> Products { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}
