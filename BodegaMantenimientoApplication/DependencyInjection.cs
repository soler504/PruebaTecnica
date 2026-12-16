using BodegaMantenimientoApplication.InterfacesServices;
using BodegaMantenimientoApplication.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BodegaMantenimientoApplication
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ITecnicoService, TecnicoService>();
            services.AddScoped<IHerramientaService, HerramientaService>();
            services.AddScoped<IPrestamoService, PrestamoService>();
            services.AddScoped<IEstadoService, EstadoService>();

            return services;
        }
    }
}
