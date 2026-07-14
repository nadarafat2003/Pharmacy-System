using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmacySystem.Application.Interfaces.Security;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Enums;
using PharmacySystem.Infrastructure.Persistence.Context;

namespace PharmacySystem.Infrastructure.Persistence.Seeding;

public class Seeder
{

    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<Seeder> _logger;

    public Seeder(
        ApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ILogger<Seeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            if (await _context.Users.AnyAsync(x => x.Role == UserRoles.Admin))
            {
                _logger.LogInformation("Admin user already exists.");
                return;
            }

            var admin = new User
            {
                FullName = "System Admin",
                UserName = "admin",
                Email = "admin@pharmacy.com",
                PasswordHash = _passwordHasher.Hash("P@ssw0rd"),
                Role = UserRoles.Admin
            };

            await _context.Users.AddAsync(admin);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin user created successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while seeding admin user.");
        }
    }
}
