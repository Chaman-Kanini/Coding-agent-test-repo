namespace ECommercePlatform.Api.Features.OrderItem;

public static class OrderItemEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api");
        group.MapGet("/order-items", ListOrderItems);
        group.MapGet("/order-items/{id:guid}", GetOrderItem);
        group.MapPost("/order-items", CreateOrderItem);
        group.MapPut("/order-items/{id:guid}", UpdateOrderItem);
        group.MapDelete("/order-items/{id:guid}", DeleteOrderItem);
    }

    private static Task<IResult> ListOrderItems(IOrderItemService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> GetOrderItem(Guid id, IOrderItemService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> CreateOrderItem(global::ECommercePlatform.Api.Entities.OrderItem body, IOrderItemService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> UpdateOrderItem(Guid id, global::ECommercePlatform.Api.Entities.OrderItem body, IOrderItemService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> DeleteOrderItem(Guid id, IOrderItemService service, CancellationToken cancellationToken) => throw new NotImplementedException();
}
