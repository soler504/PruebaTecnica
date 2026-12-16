namespace BodegaMantenimientoDomain.Entities
{
    public class Prestamos
    {
        public int Id { get; set; }
        public int TecnicoId { get; set; }
        public int HerramientaId { get; set; }
        public int Cantidad { get; set; }
        public double ValorReposicion { get; set; }
        public DateTime FechaSalida { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public int DiasPrestamos { get; set; }
        public int EstadoId { get; set; }
        public bool EstaAnulado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
