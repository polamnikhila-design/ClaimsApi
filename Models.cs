using Microsoft.EntityFrameworkCore;

namespace ClaimsApi;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public List<Policy> Policies { get; set; } = [];
}

public class Policy
{
    public int Id { get; set; }
    public string PolicyNumber { get; set; } = "";
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public List<Claim> Claims { get; set; } = [];
}

public class Claim
{
    public int Id { get; set; }
    [Precision(18, 2)]
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pending";
    public int PolicyId { get; set; }
    public Policy? Policy { get; set; }
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Policy> Policies => Set<Policy>();
    public DbSet<Claim> Claims => Set<Claim>();
}