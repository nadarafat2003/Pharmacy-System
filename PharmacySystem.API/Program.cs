using Microsoft.EntityFrameworkCore;
using PharmacySystem.API.Extensions;
using PharmacySystem.API.Handlers;
using PharmacySystem.Infrastructure;
using PharmacySystem.Infrastructure.Persistence.Context;
using PharmacySystem.Infrastructure.Persistence.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddSwaggerWithJwt();

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

await InitializeDatabaseAsync(app);

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();

static async Task InitializeDatabaseAsync(WebApplication app)
{
    await using AsyncServiceScope scope =
        app.Services.CreateAsyncScope();

    ApplicationDbContext context =
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    await context.Database.MigrateAsync();

    Seeder seeder = scope.ServiceProvider.GetRequiredService<Seeder>();

    await seeder.SeedAsync();
}
