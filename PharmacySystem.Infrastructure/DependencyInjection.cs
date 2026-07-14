using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using PharmacySystem.Application.Interfaces.Repositories;
using PharmacySystem.Application.Interfaces.Security;
using PharmacySystem.Application.Interfaces.IService;
using PharmacySystem.Application.Services;
using PharmacySystem.Application.Validators.Treasuries;
using PharmacySystem.Application.Authentication.Options;
using PharmacySystem.Infrastructure.Persistence.Context;
using PharmacySystem.Infrastructure.Persistence.Seeding;
using PharmacySystem.Infrastructure.Repositories.User;
using PharmacySystem.Infrastructure.Repositories.Treasuries;
using PharmacySystem.Infrastructure.Security;
using System.Security.Claims;
using System.Text;

namespace PharmacySystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDatabase(configuration);
        services.AddJwtAuthentication(configuration);

        // FluentValidation
        services.AddFluentValidationAutoValidation();

        services.AddValidatorsFromAssemblyContaining<
            CreateTreasuryRequestValidator>();

  

        // Infrastructure Services
        services.AddScoped<Seeder>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ITreasuryRepository, TreasuryRepository>();
        services.AddScoped<ITreasuryService, TreasuryService>();


        return services;
    }

    private static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        return services;
    }

    private static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        IConfigurationSection jwtSection =
            configuration.GetSection(JwtOptions.SectionName);

        services
            .AddOptions<JwtOptions>()
            .Bind(jwtSection)
            .Validate(
                options =>
                    !string.IsNullOrWhiteSpace(options.Issuer),
                "JWT Issuer is required.")
            .Validate(
                options =>
                    !string.IsNullOrWhiteSpace(options.Audience),
                "JWT Audience is required.")
            .Validate(
                options =>
                    !string.IsNullOrWhiteSpace(options.Key) &&
                    options.Key.Length >= 32,
                "JWT Key must contain at least 32 characters.")
            .Validate(
                options => options.AccessTokenMinutes > 0,
                "JWT expiration must be greater than zero.")
            .ValidateOnStart();

        JwtOptions jwtOptions =
            jwtSection.Get<JwtOptions>()
            ?? throw new InvalidOperationException(
                "JWT configuration is missing.");

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOptions.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwtOptions.Audience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    jwtOptions.Key)),

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,

                        NameClaimType = ClaimTypes.Name,
                        RoleClaimType = ClaimTypes.Role
                    };
            });

        services.AddAuthorization();

        return services;
    }
}
