using System.Reflection;
using Microsoft.OpenApi.Models;
using PharmacySystem.Application.DTOs.Auth;
using PharmacySystem.Common.Extensions.Pagination;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Infrastructure;

namespace PharmacySystem.API.Extensions;

/// <summary>
/// Provides Swagger and OpenAPI registration extensions for the API.
/// </summary>
public static class SwaggerExtensions
{
    /// <summary>
    /// Registers OpenAPI documentation, XML comments, and JWT bearer security.
    /// </summary>
    /// <param name="services">The application service collection.</param>
    /// <returns>The same service collection for fluent configuration.</returns>
    public static IServiceCollection AddSwaggerWithJwt(
        this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(
                "v1",
                new OpenApiInfo
                {
                    Title = "Pharmacy System API",
                    Version = "v1",
                    Description =
                        "API for authentication and pharmacy treasury management."
                });

            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Description =
                        "Enter the JWT access token without the 'Bearer' prefix."
                });

            options.AddSecurityRequirement(
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });

            Assembly[] documentedAssemblies =
            [
                Assembly.GetExecutingAssembly(),
                typeof(RegisterRequest).Assembly,
                typeof(DependencyInjection).Assembly,
                typeof(Treasury).Assembly,
                typeof(PageParameters).Assembly
            ];

            foreach (Assembly assembly in documentedAssemblies.Distinct())
            {
                string xmlFile = $"{assembly.GetName().Name}.xml";
                string xmlPath = Path.Combine(
                    AppContext.BaseDirectory,
                    xmlFile);

                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(
                        xmlPath,
                        includeControllerXmlComments: true);
                }
            }
        });

        return services;
    }
}
