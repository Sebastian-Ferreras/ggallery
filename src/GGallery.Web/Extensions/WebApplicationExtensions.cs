using GGallery.Core.Interfaces;
using GGallery.Data;
using GGallery.Data.Seed;
using Microsoft.EntityFrameworkCore;

namespace GGallery.Web.Extensions;

public static class WebApplicationExtensions
{
    private const string SeedEnabledKey = "Seed:Enabled";

    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();

        if (app.Configuration.GetValue<bool>(SeedEnabledKey))
        {
            await DbSeeder.SeedAsync(
                context,
                services.GetRequiredService<IPasswordHasher>(),
                services.GetRequiredService<TimeProvider>());
        }
    }
}
