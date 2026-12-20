using VyshMarket.Contracts;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace VyshMarket.Infrastructure.Errors;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var status = exception switch
        {
            ArgumentException => StatusCodes.Status400BadRequest,
            BadHttpRequestException bad => bad.StatusCode,
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            NpgsqlException { IsTransient: true } or TimeoutException => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status500InternalServerError
        };

        if (status >= 500)
        {
            logger.LogError(exception, "Ошибка обработки запроса");
        }

        var detail = status >= 500 ? "Не удалось выполнить операцию." : exception.Message;
        await Results.Problem(statusCode: status, detail: detail).ExecuteAsync(context);
        return true;
    }
}
