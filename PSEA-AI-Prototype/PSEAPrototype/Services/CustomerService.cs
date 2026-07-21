using Microsoft.EntityFrameworkCore;
using PSEAPrototype.Data;
using PSEAPrototype.Models;

namespace PSEAPrototype.Services;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _db;

    public CustomerService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync() =>
        await _db.Customers.ToListAsync();

    public async Task<CustomerCreateResult> CreateAsync(Customer customer)
    {
        var emailExists = await _db.Customers
            .AnyAsync(c => c.Email.ToLower() == customer.Email.ToLower());

        if (emailExists)
            return CustomerCreateResult.Fail("A customer with this email already exists.");

        _db.Customers.Add(customer);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Falls back on a race where two requests pass the check above concurrently;
            // the unique index on Email is the actual source of truth.
            return CustomerCreateResult.Fail("A customer with this email already exists.");
        }

        return CustomerCreateResult.Ok(customer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _db.Customers.FindAsync(id);

        if (customer is null)
            return false;

        _db.Customers.Remove(customer);
        await _db.SaveChangesAsync();

        return true;
    }
}
