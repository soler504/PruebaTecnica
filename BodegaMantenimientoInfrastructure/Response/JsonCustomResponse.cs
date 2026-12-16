namespace BodegaMantenimientoInfrastructure.Response
{
    public class JsonCustomResponse<T>
    {
        public T? Data { get; set; }
        public string Message { get; set; } = null!;
        public bool IsOk { get; set; }

        public static JsonCustomResponse<T> BadRequest(string message)
        {
            return new JsonCustomResponse<T>()
            {
                Message = message,
                IsOk = false
            };
        }

        public static JsonCustomResponse<T> Success(T? data)
        {
            return new JsonCustomResponse<T>()
            {
                Data = data,
                IsOk = true
            };
        }
    }
}
