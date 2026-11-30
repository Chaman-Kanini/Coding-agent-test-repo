namespace ECommercePlatform.Api.Features.Product;

public class ProductService : IProductService
{
    public Task<IReadOnlyList<global::ECommercePlatform.Api.Entities.Product>> ListProductsAsync(CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Product?> GetProductAsync(Guid id, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Product> CreateProductAsync(global::ECommercePlatform.Api.Entities.Product entity, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Product> UpdateProductAsync(Guid id, global::ECommercePlatform.Api.Entities.Product entity, CancellationToken cancellationToken) => throw new NotImplementedException();
    public global::System.Threading.Tasks.Task DeleteProductAsync(Guid id, CancellationToken cancellationToken) => throw new NotImplementedException();
}
