using BodegaMantenimientoDomain.RepositoriesInterfaces;
using BodegaMantenimientoInfrastructure.Persistence.Context;
using BodegaMantenimientoInfrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BodegaMantenimientoInfrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            string connectionString = configuration["ConnectionString"] ?? string.Empty;

            services.AddDbContextFactory<BodegaMantenimientoDbContext>(x =>
            {
                x.UseSqlServer(connectionString);
            });

            services.AddScoped<ITecnicoRepository, TecnicoRepository>();
            services.AddScoped<IHerramientaRepository, HerramientaRepository>();
            services.AddScoped<IPrestamoRepository, PrestamoRepository>();
            services.AddScoped<IEstadoRepository, EstadoRepository>();

            return services;
        }
    }
}
