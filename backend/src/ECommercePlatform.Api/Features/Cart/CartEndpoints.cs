namespace ECommercePlatform.Api.Features.Cart;

public static class CartEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api");
        group.MapGet("/carts", ListCarts);
        group.MapGet("/carts/{id:guid}", GetCart);
        group.MapPost("/carts", CreateCart);
        group.MapPut("/carts/{id:guid}", UpdateCart);
        group.MapDelete("/carts/{id:guid}", DeleteCart);
    }

    private static Task<IResult> ListCarts(ICartService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> GetCart(Guid id, ICartService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> CreateCart(global::ECommercePlatform.Api.Entities.Cart body, ICartService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> UpdateCart(Guid id, global::ECommercePlatform.Api.Entities.Cart body, ICartService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> DeleteCart(Guid id, ICartService service, CancellationToken cancellationToken) => throw new NotImplementedException();
}
