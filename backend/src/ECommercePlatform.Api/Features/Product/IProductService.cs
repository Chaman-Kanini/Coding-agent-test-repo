namespace ECommercePlatform.Api.Features.Product;

public interface IProductService
{
    Task<IReadOnlyList<global::ECommercePlatform.Api.Entities.Product>> ListProductsAsync(CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Product?> GetProductAsync(Guid id, CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Product> CreateProductAsync(global::ECommercePlatform.Api.Entities.Product entity, CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Product> UpdateProductAsync(Guid id, global::ECommercePlatform.Api.Entities.Product entity, CancellationToken cancellationToken);
    global::System.Threading.Tasks.Task DeleteProductAsync(Guid id, CancellationToken cancellationToken);
}
