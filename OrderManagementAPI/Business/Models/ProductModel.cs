namespace OrderManagementAPI.Business.Models;

public class ProductModel
{
    public Guid Id { get; set; }
    public string DisplayName { get; set; }
    public decimal Price { get; set; }
    public int? Quantity { get; set; }
    public DiscountModel? Discount { get; set; }
    public decimal TotalPrice { get; set; }
}
