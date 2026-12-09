using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            var seedPath = Path.Combine(app.Environment.ContentRootPath,"wwwroot", "Files");

            if (pendingMigrations.Count > 0)
            {
                logger.LogInformation($"Applying {pendingMigrations.Count} Pending Migrations.");
                await dbContext.Database.MigrateAsync();
            }

            await GymDataSeeding.SeedAsync(dbContext, seedPath, logger);
        }
    }
}
