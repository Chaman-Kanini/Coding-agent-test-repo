
using ECommercePlatform.Api.Features.Product;
using ECommercePlatform.Api.Features.Customer;
using ECommercePlatform.Api.Features.Order;
using ECommercePlatform.Api.Features.OrderItem;
using ECommercePlatform.Api.Features.Cart;

namespace ECommercePlatform.Api.Features;

public static class FeatureRegistration
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderItemService, OrderItemService>();
        services.AddScoped<ICartService, CartService>();
        return services;
    }

    public static IEndpointRouteBuilder MapFeatures(this IEndpointRouteBuilder app)
    {
        ProductEndpoints.Map(app);
        CustomerEndpoints.Map(app);
        OrderEndpoints.Map(app);
        OrderItemEndpoints.Map(app);
        CartEndpoints.Map(app);
        return app;
    }
}
