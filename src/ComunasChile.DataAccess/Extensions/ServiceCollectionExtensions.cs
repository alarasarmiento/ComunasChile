using ComunasChile.DataAccess.Configuration;
using ComunasChile.DataAccess.Helpers;
using ComunasChile.DataAccess.Repositories.Implementations;
using ComunasChile.DataAccess.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ComunasChile.DataAccess.Extensions;

/// <summary>
/// Extensiones de registro para inyeccion de dependencias.
/// La factoria de conexiones se registra como <b>Singleton</b> (patron requerido)
/// y los repositorios como Scoped, siguiendo las convenciones de EF Core / ADO.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddComunasChileDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddOptions<DataAccessOptions>()
                .Bind(configuration.GetSection(DataAccessOptions.SectionName))
                .Validate(o => !string.IsNullOrWhiteSpace(o.ConnectionString),
                          "Debe configurarse 'DataAccess:ConnectionString'.")
                .ValidateOnStart();

        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();

        services.AddScoped<IRegionRepository, RegionRepository>();
        services.AddScoped<IComunaRepository, ComunaRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();

        return services;
    }
}
