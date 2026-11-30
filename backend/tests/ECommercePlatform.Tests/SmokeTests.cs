using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using ECommercePlatform.Api.Features.Product;
using ECommercePlatform.Api.Features.Customer;
using ECommercePlatform.Api.Features.Order;
using ECommercePlatform.Api.Features.OrderItem;
using ECommercePlatform.Api.Features.Cart;

namespace ECommercePlatform.Tests;

public class SmokeTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_answers_ok()
    {
        var response = await factory.CreateClient().GetAsync("/health");
        Assert.True(response.IsSuccessStatusCode);
    }

    [Fact]
    public void Every_feature_service_is_registered()
    {
        using var scope = factory.Services.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetService<IProductService>());
        Assert.NotNull(scope.ServiceProvider.GetService<ICustomerService>());
        Assert.NotNull(scope.ServiceProvider.GetService<IOrderService>());
        Assert.NotNull(scope.ServiceProvider.GetService<IOrderItemService>());
        Assert.NotNull(scope.ServiceProvider.GetService<ICartService>());
    }

    [Fact]
    public void The_api_has_its_entities()
    {
        Assert.NotNull(typeof(ECommercePlatform.Api.Entities.Product));
        Assert.NotNull(typeof(ECommercePlatform.Api.Entities.Customer));
        Assert.NotNull(typeof(ECommercePlatform.Api.Entities.Order));
        Assert.NotNull(typeof(ECommercePlatform.Api.Entities.OrderItem));
        Assert.NotNull(typeof(ECommercePlatform.Api.Entities.Cart));
    }
}
