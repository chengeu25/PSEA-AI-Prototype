using PSEAPrototype.Models;

namespace PSEAPrototype.Services;

public interface ICustomerService
{
    Task<IEnumerable<Customer>> GetAllAsync();
    Task<CustomerCreateResult> CreateAsync(Customer customer);
    Task<bool> DeleteAsync(int id);
}

public class CustomerCreateResult
{
    public bool Success { get; init; }
    public Customer? Customer { get; init; }
    public string? ErrorMessage { get; init; }

    public static CustomerCreateResult Ok(Customer customer) =>
        new() { Success = true, Customer = customer };

    public static CustomerCreateResult Fail(string errorMessage) =>
        new() { Success = false, ErrorMessage = errorMessage };
}
