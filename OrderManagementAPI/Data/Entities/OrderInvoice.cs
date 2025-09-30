namespace OrderManagementAPI.Data.Entities;

public class OrderInvoice
{
    public Guid Id { get; set; }
    public Order Order { get; set; }
    public decimal OrderPrice { get; set; }
}
