using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tenant>()
            .HasIndex(x => x.Domain)
            .IsUnique();

        modelBuilder.Entity<Tenant>()
            .Property(x => x.Name)
            .IsRequired();

        modelBuilder.Entity<Tenant>()
            .Property(x => x.Domain)
            .IsRequired();

        modelBuilder.Entity<Tenant>()
            .Property(x => x.Email)
            .IsRequired();

        modelBuilder.Entity<Tenant>()
            .Property(x => x.Phone)
            .IsRequired();
    }
}
