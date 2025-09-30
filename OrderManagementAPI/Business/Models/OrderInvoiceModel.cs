namespace OrderManagementAPI.Business.Models;

public class OrderInvoiceModel
{
    public Guid Id { get; set; }
    public OrderModel Order { get; set; }
    public decimal OrderPrice { get; set; }
}
