namespace ECommercePlatform.Api.Features.Customer;

public static class CustomerEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api");
        group.MapGet("/customers", ListCustomers);
        group.MapGet("/customers/{id:guid}", GetCustomer);
        group.MapPost("/customers", CreateCustomer);
        group.MapPut("/customers/{id:guid}", UpdateCustomer);
        group.MapDelete("/customers/{id:guid}", DeleteCustomer);
    }

    private static Task<IResult> ListCustomers(ICustomerService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> GetCustomer(Guid id, ICustomerService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> CreateCustomer(global::ECommercePlatform.Api.Entities.Customer body, ICustomerService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> UpdateCustomer(Guid id, global::ECommercePlatform.Api.Entities.Customer body, ICustomerService service, CancellationToken cancellationToken) => throw new NotImplementedException();

    private static Task<IResult> DeleteCustomer(Guid id, ICustomerService service, CancellationToken cancellationToken) => throw new NotImplementedException();
}
