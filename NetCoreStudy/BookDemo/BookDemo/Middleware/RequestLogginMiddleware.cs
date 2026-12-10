using System.Diagnostics;

namespace BookDemo.Middleware
{
    public class RequestLogginMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLogginMiddleware> _logger;

        public RequestLogginMiddleware(RequestDelegate next, ILogger<RequestLogginMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch sw = Stopwatch.StartNew();

            await _next(context);

            sw.Stop();

            _logger.LogInformation(
                "请求 {Method} {Path} 返回 {StatusCode}，耗时 {ElapsedMs} ms，TraceId {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                sw.ElapsedMilliseconds,
                Activity.Current?.Id);


        }

    }
}
