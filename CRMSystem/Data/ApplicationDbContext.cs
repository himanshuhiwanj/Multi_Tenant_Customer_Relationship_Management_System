using CRMSystem.Models;
using CRMSystem.Services;
using Microsoft.EntityFrameworkCore;

namespace CRMSystem.Data;

public class ApplicationDbContext : DbContext
{
    private readonly ITenantService _tenantService;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
        ITenantService tenantService) : base(options)
    {
        _tenantService = tenantService;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global Query Filter — Users filtered by current tenant
        // Filter is skipped when TenantId is 0 (unauthenticated / auth flows)
        modelBuilder.Entity<User>()
            .HasQueryFilter(u => _tenantService.GetTenantId() == 0 || u.TenantId == _tenantService.GetTenantId());

        // Global Query Filter — Customers always filtered by current tenant
        modelBuilder.Entity<Customer>()
            .HasQueryFilter(c => _tenantService.GetTenantId() == 0 || c.TenantId == _tenantService.GetTenantId());

        // Relationships
        modelBuilder.Entity<Tenant>()
            .HasMany(t => t.Users)
            .WithOne(u => u.Tenant)
            .HasForeignKey(u => u.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Tenant>()
            .HasMany(t => t.Customers)
            .WithOne(c => c.Tenant)
            .HasForeignKey(c => c.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Unique constraint on User email (per tenant)
        modelBuilder.Entity<User>()
            .HasIndex(u => new { u.Email, u.TenantId })
            .IsUnique();
    }
}
