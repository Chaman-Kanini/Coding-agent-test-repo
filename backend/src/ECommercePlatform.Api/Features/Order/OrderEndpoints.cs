namespace ECommercePlatform.Api.Features.Order;

public static class OrderEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api");
        group.MapGet("/orders", ListOrders);
        group.MapGet("/orders/{id:guid}", GetOrder);
        group.MapPost("/orders", CreateOrder);
        group.MapPut("/orders/{id:guid}", UpdateOrder);
        group.MapDelete("/orders/{id:guid}", DeleteOrder);
    }

    private static Task<IResult> ListOrders(IOrderService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> GetOrder(Guid id, IOrderService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> CreateOrder(global::ECommercePlatform.Api.Entities.Order body, IOrderService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> UpdateOrder(Guid id, global::ECommercePlatform.Api.Entities.Order body, IOrderService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> DeleteOrder(Guid id, IOrderService service, CancellationToken cancellationToken) => throw new NotImplementedException();
}
