using GGallery.Core.Interfaces;
using GGallery.Core.Services;
using GGallery.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GGallery.Web.Extensions;

public static class ServiceCollectionExtensions
{
    private const string ConnectionName = "DefaultConnection";

    public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        // La ruta relativa de SQLite se resuelve contra ContentRootPath y no contra el directorio de ejecucion
        var connectionString = new SqliteConnectionStringBuilder(configuration.GetConnectionString(ConnectionName));
        connectionString.DataSource = Path.Combine(environment.ContentRootPath, connectionString.DataSource);

        return services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString.ToString()));
    }

    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

        return services;
    }
}
