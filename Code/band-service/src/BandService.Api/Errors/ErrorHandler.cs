using Microsoft.AspNetCore.Diagnostics;

namespace BandService.Api.Errors;

/// <summary>
/// Fängt alle Fehler ab, die bis ganz nach oben kommen, und gibt sie im Format aus dem API-Contract zurück.
/// Datenbank weg gibt 503, alles andere 500. Der Stacktrace kommt nur ins Log, nie in die Antwort.
/// </summary>
public class ErrorHandler(ILogger<ErrorHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        int statusCode;
        ErrorResponse body;

        if (exception is DatabaseUnavailableException)
        {
            logger.LogWarning(exception, "Datenbank nicht erreichbar");
            statusCode = StatusCodes.Status503ServiceUnavailable;
            body = new ErrorResponse(
                ErrorCodes.DatabaseUnavailable,
                "Die Datenbank ist gerade nicht erreichbar. Bitte später nochmals versuchen.");
        }
        else
        {
            logger.LogError(exception, "Unerwarteter Fehler");
            statusCode = StatusCodes.Status500InternalServerError;
            body = new ErrorResponse(
                ErrorCodes.InternalError,
                "Es ist ein unerwarteter Fehler aufgetreten.");
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(body, cancellationToken);
        return true;
    }
}
