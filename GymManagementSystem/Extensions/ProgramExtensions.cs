using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using GymManagementSystem.Entities.Identites;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Extensions
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {

            // Manual Seeding
            // 1. Hold Container 
            using var scope = app.Services.CreateScope();

            // 2. Serve Services needed for seeding
            var context = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            // 3. Check Pending Migrations & Apply it
            var pending = await context.Database.GetPendingMigrationsAsync();
            if (pending.Count() > 0)
            {
                await context.Database.MigrateAsync();
            }

            // 4. Seeding
            var seedFolderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");

            // Multiple Projects
            //var seedFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");
            await GymDataSeeding.SeedAsync(context, seedFolderPath, logger);

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await IdentityDataSeeding.SeedIdentityAsync(userManager, roleManager, logger);
        }
    }
}
