namespace BodegaMantenimientoDomain.Dtos
{
    public class PrestamoDto
    {
        public int TecnicoId { get; set; }
        public int HerramientaId { get; set; }
        public double ValorReposicion {  get; set; }
        public DateTime FechaSalida { get; set; }
        public int Cantidad { get; set; }
        public int DiasPrestamos { get; set; }
    }
}
