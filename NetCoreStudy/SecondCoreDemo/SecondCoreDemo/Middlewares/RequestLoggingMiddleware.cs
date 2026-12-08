using System.Diagnostics;

namespace SecondCoreDemo.Middlewares;

/// <summary>
/// 请求日志中间件：记录请求方法、路径、状态码、耗时，并写入响应头 X-Elapsed-Ms。
/// 约定式写法：构造函数接收下一个中间件的 RequestDelegate。
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // 调用管道里的下一个中间件（最终到达控制器）
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var elapsedMs = stopwatch.ElapsedMilliseconds;

            // 响应已经开始输出时，响应头已只读，不能再改
            if (!context.Response.HasStarted)
            {
                context.Response.Headers["X-Elapsed-Ms"] = elapsedMs.ToString();
            }

            _logger.LogInformation(
                "HTTP {Method} {Path} => {StatusCode}，耗时 {ElapsedMs} ms，IP {RemoteIp}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                elapsedMs,
                context.Connection.RemoteIpAddress);
        }
    }
}
