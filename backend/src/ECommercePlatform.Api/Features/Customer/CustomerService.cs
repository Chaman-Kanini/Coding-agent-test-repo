namespace ECommercePlatform.Api.Features.Customer;

public class CustomerService : ICustomerService
{
    public Task<IReadOnlyList<global::ECommercePlatform.Api.Entities.Customer>> ListCustomersAsync(CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Customer?> GetCustomerAsync(Guid id, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Customer> CreateCustomerAsync(global::ECommercePlatform.Api.Entities.Customer entity, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<global::ECommercePlatform.Api.Entities.Customer> UpdateCustomerAsync(Guid id, global::ECommercePlatform.Api.Entities.Customer entity, CancellationToken cancellationToken) => throw new NotImplementedException();
    public global::System.Threading.Tasks.Task DeleteCustomerAsync(Guid id, CancellationToken cancellationToken) => throw new NotImplementedException();
}
