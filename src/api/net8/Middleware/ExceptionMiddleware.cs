using System.Net;
using System.Text.Json;

namespace MediScan.Api.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = 200;

        var response = ParseException(exception);

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var result = JsonSerializer.Serialize(response, options);
        await context.Response.WriteAsync(result);
    }

    private static MiddlewareResponse ParseException(Exception exception)
    {
        var msg = exception.Message.ToLower();

        if (msg.Contains("rate limit") || msg.Contains("429") || msg.Contains("over_email_send"))
            return MiddlewareResponse.Error(429, "请求过于频繁，请稍后再试");

        if (msg.Contains("user already") || msg.Contains("already registered"))
            return MiddlewareResponse.Error(400, "该邮箱已注册");

        if (msg.Contains("invalid login credentials") || msg.Contains("invalid credentials"))
            return MiddlewareResponse.Error(400, "邮箱或密码错误");

        if (msg.Contains("余额不足"))
            return MiddlewareResponse.Error(400, exception.Message);

        if (exception is UnauthorizedAccessException || msg.Contains("未授权") || msg.Contains("unauthorized"))
            return MiddlewareResponse.Error(401, "未授权访问");

        if (exception is KeyNotFoundException || msg.Contains("不存在") || msg.Contains("not found"))
            return MiddlewareResponse.Error(404, exception.Message);

        if (exception is ArgumentException)
            return MiddlewareResponse.Error(400, exception.Message);

        if (msg.Contains("注册失败: "))
            return MiddlewareResponse.Error(400, msg.Replace("注册失败: ", ""));

        if (msg.Contains("登录失败: "))
            return MiddlewareResponse.Error(400, msg.Replace("登录失败: ", ""));

        if (msg.Contains("网络") || msg.Contains("network"))
            return MiddlewareResponse.Error(500, "网络连接失败");

        if (msg.Contains("timeout"))
            return MiddlewareResponse.Error(500, "请求超时，请重试");

        return MiddlewareResponse.Error(500, "服务器内部错误");
    }
}

public class MiddlewareResponse
{
    public int Code { get; set; }
    public string Message { get; set; } = "";
    public object? Data { get; set; }

    public static MiddlewareResponse Success(string message = "操作成功")
    {
        return new MiddlewareResponse { Code = 200, Message = message };
    }

    public static MiddlewareResponse Success(object data, string message = "操作成功")
    {
        return new MiddlewareResponse { Code = 200, Message = message, Data = data };
    }

    public static MiddlewareResponse Error(int code, string message)
    {
        return new MiddlewareResponse { Code = code, Message = message };
    }
}

public class MiddlewareResponse<T> : MiddlewareResponse
{
    public new T? Data { get; set; }

    public static MiddlewareResponse<T> Success(T data, string message = "操作成功")
    {
        return new MiddlewareResponse<T> { Code = 200, Message = message, Data = data };
    }

    public new static MiddlewareResponse<T> Error(int code, string message)
    {
        return new MiddlewareResponse<T> { Code = code, Message = message };
    }
}

public static class ExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionMiddleware>();
    }
}
