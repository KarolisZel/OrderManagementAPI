namespace OrderManagementAPI.Business.Models;

public class OrderModel
{
    public Guid Id { get; set; }
    public List<ProductModel> Products { get; set; } = [];
}
