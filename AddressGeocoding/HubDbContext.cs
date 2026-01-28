using Microsoft.EntityFrameworkCore;

namespace AddressGeocoding;

public class HubDbContext : DbContext
{
    public HubDbContext(DbContextOptions<HubDbContext> options)
        : base(options)
    {
    }
    public DbSet<Address> Addresses => Set<Address>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>()
            .ToTable("Addresses");
    }

}