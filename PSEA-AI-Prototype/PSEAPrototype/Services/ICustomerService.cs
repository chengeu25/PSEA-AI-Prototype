using PSEAPrototype.Models;

namespace PSEAPrototype.Services;

public interface ICustomerService
{
    Task<IEnumerable<Customer>> GetAllAsync();
    Task<Customer> CreateAsync(Customer customer);
}
