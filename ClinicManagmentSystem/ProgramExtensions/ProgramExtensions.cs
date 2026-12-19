
using ClinicManagmentSystem.Context;
using ClinicManagmentSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem;

public static class ProgramExtensions
{
    public static async Task<WebApplication> MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDataSeeder>>();

        var pendings = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

        if (pendings.Count > 0)
        {
            await dbContext.Database.MigrateAsync();
            logger.LogInformation($"Applying {pendings.Count} pending migrations");
        }


        var folderPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");

        await ClinicDataSeeder.SeedAsync(dbContext, folderPath, logger);

        return app;
    }
}