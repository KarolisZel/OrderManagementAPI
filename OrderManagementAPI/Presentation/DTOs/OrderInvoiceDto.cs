namespace OrderManagementAPI.Presentation.DTOs;

public class OrderInvoiceDto
{
    public Guid Id { get; set; }
    public OrderDto Order { get; set; }
    public decimal OrderPrice { get; set; }
}
