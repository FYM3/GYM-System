using GYMSystem.Context;
using GYMSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GYMSystem
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrateAndSeed(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dBContext = scope.ServiceProvider.GetRequiredService<GymDBContext>();

            if ((await dBContext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dBContext.Database.MigrateAsync();
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dBContext, folderPath);

            return app;
        }

    }
}
