namespace BodegaMantenimientoDomain.Entities
{
    public class Tecnicos
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public int CuadrillaId { get; set; }
    }
}
