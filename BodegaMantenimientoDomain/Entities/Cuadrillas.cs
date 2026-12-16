namespace BodegaMantenimientoDomain.Entities
{
    public class Cuadrillas
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public int DepartamentoId { get; set; }
    }
}
