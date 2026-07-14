using Microsoft.EntityFrameworkCore;
using PharmacySystem.Common.Extensions.SoftDelete;
using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Infrastructure.Persistence.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Treasury> Treasuries => Set<Treasury>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);

        modelBuilder.ApplySoftDeleteQueryFilter();
    }
}