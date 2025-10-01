using OrderManagementAPI.Business.Services;
using OrderManagementAPI.Data.Repositories;

namespace OrderManagementAPI;

public static class StartupExtensions
{
    public static void RegisterServices(this WebApplicationBuilder builder)
    {
        // Instantiate product
        builder.Services.AddScoped<ProductRepository>();
        builder.Services.AddScoped<ProductService>();

        // Instantiate discount
        builder.Services.AddScoped<DiscountRepository>();
        builder.Services.AddScoped<DiscountService>();

        // Instantiate order
        builder.Services.AddScoped<OrderRepository>();
        builder.Services.AddScoped<OrderService>();
    }
}
