using Microsoft.EntityFrameworkCore;
using OrderManagementAPI.Data.Entities;

namespace OrderManagementAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Discount> Discounts { get; set; }
    public DbSet<OrderInvoice> OrderInvoices { get; set; }
}
