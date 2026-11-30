namespace ECommercePlatform.Api.Features.Order;

public class OrderService : IOrderService
{
    public Task<IReadOnlyList<global::ECommercePlatform.Api.Entities.Order>> ListOrdersAsync(CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Order?> GetOrderAsync(Guid id, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Order> CreateOrderAsync(global::ECommercePlatform.Api.Entities.Order entity, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Order> UpdateOrderAsync(Guid id, global::ECommercePlatform.Api.Entities.Order entity, CancellationToken cancellationToken) => throw new NotImplementedException();
    public global::System.Threading.Tasks.Task DeleteOrderAsync(Guid id, CancellationToken cancellationToken) => throw new NotImplementedException();
}
