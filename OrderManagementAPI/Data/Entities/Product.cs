namespace OrderManagementAPI.Data.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int? Quantity { get; set; }
    public Discount? Discount { get; set; }
    public bool IsDiscounted { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}
