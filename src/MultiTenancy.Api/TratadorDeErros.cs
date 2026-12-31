using Microsoft.AspNetCore.Diagnostics;
using MultiTenancy.Domain.Comum;

namespace MultiTenancy.Api;

/// <summary>Converte erros de domínio em ProblemDetails; os demais seguem como 500.</summary>
internal class TratadorDeErros(IProblemDetailsService problemas) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
    {
        if (ex is not DomainException)
            return false;

        http.Response.StatusCode = ex switch
        {
            NaoEncontradoException => StatusCodes.Status404NotFound,
            ConflitoException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };

        return await problemas.TryWriteAsync(new()
        {
            HttpContext = http,
            ProblemDetails = { Status = http.Response.StatusCode, Detail = ex.Message }
        });
    }
}
