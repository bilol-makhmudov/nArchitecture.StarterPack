using ArchForge.Core.Bases;
using ArchForge.Core.CrossCuttingConcerns.Logging;
using ArchForge.Core.CrossCuttingConcerns.Logging.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Net;
using System.Text.Json;

namespace ArchForge.Core.CrossCuttingConcerns.Exception.WebApi.Middleware;
public class ExceptionMiddleware
{
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly ILogger _loggerService;
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next, IHttpContextAccessor contextAccessor, ILogger loggerService)
    {
        _next = next;
        _contextAccessor = contextAccessor;
        _loggerService = loggerService;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (System.Exception exception)
        {
            await LogException(context, exception);
            await HandleExceptionAsync(context.Response, exception);
        }
    }

    protected virtual async Task HandleExceptionAsync(HttpResponse response, dynamic exception)
    {
        response.Clear();
        response.ContentType = "application/json";

        var statusCode = HttpStatusCode.InternalServerError;
        string flatMessage = exception.Message.Replace("\r\n", " ").Replace("\n", " ");

        if (exception is BaseException baseEx)
        {
            statusCode = baseEx.StatusCode;
        }

        response.StatusCode = (int)statusCode;

        var result = JsonSerializer.Serialize(
            BaseResponseBuilder.Fail(flatMessage, (int)statusCode),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
        );
        await response.WriteAsync(result);
    }

    protected virtual Task LogException(HttpContext context, System.Exception exception)
    {
        string controller = context.GetRouteValue("controller")?.ToString() ?? "Unknown";
        string action = context.GetRouteValue("action")?.ToString() ?? "Unknown";
        string flatMessage = exception.InnerException != null ? exception.InnerException.Message.Replace("\r\n", " ").Replace("\n", " ") : exception.Message.Replace("\r\n", " ").Replace("\n", " ");

        List<LogParameter> logParameters = [new LogParameter { Type = context.GetType().Name, Value = flatMessage }];

        LogDetail logDetail =
            new()
            {
                MethodName = $"{controller}/{action}",
                Parameters = logParameters,
                User = _contextAccessor.HttpContext?.User.Identity?.Name ?? "?"
            };

        _loggerService.Error(JsonSerializer.Serialize(logDetail,
            new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            }));
        return Task.CompletedTask;
    }
}
