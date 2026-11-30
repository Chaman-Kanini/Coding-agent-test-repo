namespace ECommercePlatform.Api.Features.OrderItem;

public interface IOrderItemService
{
    Task<IReadOnlyList<global::ECommercePlatform.Api.Entities.OrderItem>> ListOrderItemsAsync(CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.OrderItem?> GetOrderItemAsync(Guid id, CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.OrderItem> CreateOrderItemAsync(global::ECommercePlatform.Api.Entities.OrderItem entity, CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.OrderItem> UpdateOrderItemAsync(Guid id, global::ECommercePlatform.Api.Entities.OrderItem entity, CancellationToken cancellationToken);
    global::System.Threading.Tasks.Task DeleteOrderItemAsync(Guid id, CancellationToken cancellationToken);
}
