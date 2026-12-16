namespace BodegaMantenimientoApp.Services
{
    public class RequestService
    {
        private static readonly HttpClient httpClient = new();

        public static async Task<string?> MakeRequest(HttpRequestMessage request)
        {
            try
            {
                var response = await httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var jsonresponse = await response.Content.ReadAsStringAsync();

                return jsonresponse;
            }
            catch (Exception ex)
            {
                _ = ex;
                return null;
            }
        }

        public static HttpRequestMessage GetHttpRequestMessage(string endpoint)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            return request;
        }

        public static HttpRequestMessage GetHttpRequestMessage2(string endpoint,
            string body)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            var content = new StringContent(body, null, "text/plain");
            request.Content = content;
            return request;
        }
    }
}
