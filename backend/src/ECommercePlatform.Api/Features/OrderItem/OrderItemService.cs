namespace ECommercePlatform.Api.Features.OrderItem;

public class OrderItemService : IOrderItemService
{
    public Task<IReadOnlyList<global::ECommercePlatform.Api.Entities.OrderItem>> ListOrderItemsAsync(CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.OrderItem?> GetOrderItemAsync(Guid id, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.OrderItem> CreateOrderItemAsync(global::ECommercePlatform.Api.Entities.OrderItem entity, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.OrderItem> UpdateOrderItemAsync(Guid id, global::ECommercePlatform.Api.Entities.OrderItem entity, CancellationToken cancellationToken) => throw new NotImplementedException();
    public global::System.Threading.Tasks.Task DeleteOrderItemAsync(Guid id, CancellationToken cancellationToken) => throw new NotImplementedException();
}
