using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

using System.Text.Json;
using OfferSampleProject.Core.Middlewares.Helper;

namespace OfferSampleProject.Core.Middlewares;

public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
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
            var correlationId = context.Items.TryGetValue(
                CorrelationConstants.ContextKey, out var cid)
                ? cid
                : context.TraceIdentifier;

            context.Items.TryGetValue(HttpContextLogKeys.RequestSummary, out var requestSummary);

            _logger.LogError(
                ex,
                "Unhandled exception | CorrelationId={CorrelationId} | Request={Request}",
                correlationId,
                requestSummary);

            await WriteErrorResponseAsync(context, correlationId?.ToString());
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, string correlationId)
    {
        // 1. Client bağlantısı kopmuşsa yazmaya çalışma
        if (context.RequestAborted.IsCancellationRequested)
            return;

        if (context.Response.HasStarted)
            return; // async Task içinde doğru kullanım

        //context.Response.Clear();
        //context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        //context.Response.ContentType = "application/json";

        //// JSON'u string olarak serialize et
        //var errorObj = new
        //{
        //    StatusCode = 500,
        //    Message = "Internal Server Error",
        //    CorrelationId = correlationId
        //};

        //var json = JsonSerializer.Serialize(errorObj);

        //// Async olarak response body'ye yaz
        //await context.Response.WriteAsync(json);
        try
        {
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            var errorObj = new
            {
                StatusCode = 500,
                Message = "Internal Server Error",
                CorrelationId = correlationId
            };

            var json = JsonSerializer.Serialize(errorObj);

            // 2. CancellationToken'ı geç, stream dispose olursa sessizce çık
            await context.Response.WriteAsync(json, context.RequestAborted);
        }
        catch (ObjectDisposedException) { /* stream kapandı, yapacak bir şey yok */ }
        catch (OperationCanceledException) { /* client bağlantıyı kesti */ }
        return;
    }
}