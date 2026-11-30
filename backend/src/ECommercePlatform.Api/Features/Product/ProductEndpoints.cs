namespace ECommercePlatform.Api.Features.Product;

public static class ProductEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api");
        group.MapGet("/products", ListProducts);
        group.MapGet("/products/{id:guid}", GetProduct);
        group.MapPost("/products", CreateProduct);
        group.MapPut("/products/{id:guid}", UpdateProduct);
        group.MapDelete("/products/{id:guid}", DeleteProduct);
    }

    private static Task<IResult> ListProducts(IProductService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> GetProduct(Guid id, IProductService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> CreateProduct(global::ECommercePlatform.Api.Entities.Product body, IProductService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> UpdateProduct(Guid id, global::ECommercePlatform.Api.Entities.Product body, IProductService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> DeleteProduct(Guid id, IProductService service, CancellationToken cancellationToken) => throw new NotImplementedException();
}
