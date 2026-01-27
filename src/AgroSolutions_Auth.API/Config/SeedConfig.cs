using AgroSolutions_Auth.Application.Auth;
using AgroSolutions_Auth.Domain.DTO.Settings;
using AgroSolutions_Auth.Domain.Interfaces.Services;
using AgroSolutions_Auth.Infrastructure.Data;
using AgroSolutions_Auth.Infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions_Auth.API.Config;

public static class SeedConfig
{
    public static async Task SeedDatabase(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        var dbContext = services.GetRequiredService<AgroSolutionsAuthDbContext>();
        var passwordService = services.GetRequiredService<IPasswordService>();
        var adminUserSettings = configuration.GetSection("AdminUser").Get<AdminUserSettings>();
        var seeder = new DatabaseSeeder(dbContext, passwordService, adminUserSettings!);

        await EnsureMigrationsAplied(dbContext, services);

        await seeder.SeedAsync(configuration);
    }

    private static async Task EnsureMigrationsAplied(AgroSolutionsAuthDbContext dbContext, IServiceProvider services)
    {
        var enviroment = services.GetRequiredService<IWebHostEnvironment>();
        var logger = services.GetRequiredService<ILogger<AgroSolutionsAuthDbContext>>();

        if (!enviroment.IsDevelopment())
        {
            try
            {
                logger.LogInformation("Verifying and applying database migrations...");
                await dbContext.Database.MigrateAsync();
                logger.LogInformation("Database migrations successfully applied.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while applying database migrations.");
            }

        }
        else
        {
            logger.LogInformation("Development environment detected. Skipping automatic database migration.");
        }
    }
}