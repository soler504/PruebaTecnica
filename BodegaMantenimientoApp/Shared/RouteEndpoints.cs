namespace BodegaMantenimientoApp.Shared
{
    public static class RouteEndpoints
    {
        public const string BaseUrl = "https://localhost:7138/";
        public const string ObtenerEstadosEndpoint = $"{BaseUrl}api/Estado/ObtenerEstados";
        public const string GuardarPrestamoHerramientaEndpoint = $"{BaseUrl}api/Prestamo/GuardarPrestamoHerramienta";
        public const string ObtenerTecnicosEndpoint = $"{BaseUrl}api/Tecnico/ObtenerTecnicos";
        public const string ObtenerHerramientasEndpoint = $"{BaseUrl}api/Herramientas/ObtenerHerramientas";
    }
}
