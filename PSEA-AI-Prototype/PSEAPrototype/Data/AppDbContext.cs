using Microsoft.EntityFrameworkCore;
using PSEAPrototype.Models;

namespace PSEAPrototype.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
}
