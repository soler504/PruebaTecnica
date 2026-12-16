namespace BodegaMantenimientoDomain.Entities
{
    public class Herramientas
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public int CategoriaId { get; set; }
    }
}
