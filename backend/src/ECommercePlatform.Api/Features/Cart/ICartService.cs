namespace ECommercePlatform.Api.Features.Cart;

public interface ICartService
{
    Task<IReadOnlyList<global::ECommercePlatform.Api.Entities.Cart>> ListCartsAsync(CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Cart?> GetCartAsync(Guid id, CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Cart> CreateCartAsync(global::ECommercePlatform.Api.Entities.Cart entity, CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Cart> UpdateCartAsync(Guid id, global::ECommercePlatform.Api.Entities.Cart entity, CancellationToken cancellationToken);
    global::System.Threading.Tasks.Task DeleteCartAsync(Guid id, CancellationToken cancellationToken);
}
