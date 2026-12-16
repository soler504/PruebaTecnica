using BodegaMantenimientoDomain.Dtos;
using BodegaMantenimientoDomain.Entities;
using BodegaMantenimientoDomain.Enum;
using BodegaMantenimientoDomain.RepositoriesInterfaces;
using BodegaMantenimientoInfrastructure.Persistence.Context;
using Microsoft.Extensions.Logging;

namespace BodegaMantenimientoInfrastructure.Persistence.Repositories
{
    public class PrestamoRepository(
        BodegaMantenimientoDbContext context,
        ILogger<PrestamoRepository> logger) : IPrestamoRepository
    {
        public async Task<bool> GuardarPrestamoHerramienta(PrestamoDto prestamo)
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                Prestamos nuevoPrestamo = new()
                {
                    TecnicoId = prestamo.TecnicoId,
                    HerramientaId = prestamo.HerramientaId,
                    Cantidad = prestamo.Cantidad,
                    ValorReposicion = prestamo.ValorReposicion,
                    FechaSalida = prestamo.FechaSalida,
                    DiasPrestamos = prestamo.DiasPrestamos,
                    EstadoId = (int)Estado.Prestado,
                    EstaAnulado = false,
                    FechaCreacion = DateTime.Now
                };

                await context.AddAsync(nuevoPrestamo);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, nameof(GuardarPrestamoHerramienta));
                await transaction.RollbackAsync();
                return false;
            }
        }
    }
}
