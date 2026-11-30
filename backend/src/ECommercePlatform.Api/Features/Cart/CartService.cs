namespace ECommercePlatform.Api.Features.Cart;

public class CartService : ICartService
{
    public Task<IReadOnlyList<global::ECommercePlatform.Api.Entities.Cart>> ListCartsAsync(CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Cart?> GetCartAsync(Guid id, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Cart> CreateCartAsync(global::ECommercePlatform.Api.Entities.Cart entity, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Cart> UpdateCartAsync(Guid id, global::ECommercePlatform.Api.Entities.Cart entity, CancellationToken cancellationToken) => throw new NotImplementedException();
    public global::System.Threading.Tasks.Task DeleteCartAsync(Guid id, CancellationToken cancellationToken) => throw new NotImplementedException();
}
