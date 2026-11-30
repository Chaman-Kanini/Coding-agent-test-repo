namespace ECommercePlatform.Api.Features.Order;

public interface IOrderService
{
    Task<IReadOnlyList<global::ECommercePlatform.Api.Entities.Order>> ListOrdersAsync(CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Order?> GetOrderAsync(Guid id, CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Order> CreateOrderAsync(global::ECommercePlatform.Api.Entities.Order entity, CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Order> UpdateOrderAsync(Guid id, global::ECommercePlatform.Api.Entities.Order entity, CancellationToken cancellationToken);
    global::System.Threading.Tasks.Task DeleteOrderAsync(Guid id, CancellationToken cancellationToken);
}
