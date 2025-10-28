using spr421_spotify_clone.BLL.Services;

namespace spr421_spotify_clone.Middlewares
{
    public class Last_requestMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public Last_requestMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var request = context.Request;

            var info = new
            {
                Method = request.Method,
                Path = request.Path,
                Query = request.QueryString.Value,
                Headers = request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()),
                Ip = context.Connection.RemoteIpAddress?.ToString(),
                UserAgent = request.Headers["User-Agent"].ToString()
            };

            var info_text = info.ToString();
           
            await File.WriteAllTextAsync("logs/Last.log", info_text);

            

            await _next(context);
           
        }
    }
}