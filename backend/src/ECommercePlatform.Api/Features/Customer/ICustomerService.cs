namespace ECommercePlatform.Api.Features.Customer;

public interface ICustomerService
{
    Task<IReadOnlyList<global::ECommercePlatform.Api.Entities.Customer>> ListCustomersAsync(CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Customer?> GetCustomerAsync(Guid id, CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Customer> CreateCustomerAsync(global::ECommercePlatform.Api.Entities.Customer entity, CancellationToken cancellationToken);
    Task<global::ECommercePlatform.Api.Entities.Customer> UpdateCustomerAsync(Guid id, global::ECommercePlatform.Api.Entities.Customer entity, CancellationToken cancellationToken);
    global::System.Threading.Tasks.Task DeleteCustomerAsync(Guid id, CancellationToken cancellationToken);
}
