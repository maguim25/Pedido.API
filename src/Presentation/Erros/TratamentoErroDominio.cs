using System.Text.Json;
using Domain.Errors;
using Microsoft.AspNetCore.Diagnostics;

namespace Presentation.Erros;

/// <summary>
/// Converte uma violação de regra do negócio em resposta HTTP 422.
/// </summary>
public sealed class TratamentoErroDominio(ILogger<TratamentoErroDominio> registrador) : IExceptionHandler
{
    private static readonly JsonSerializerOptions Opcoes = new(JsonSerializerDefaults.Web);

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ErroDominio erro)
            return false;

        registrador.LogInformation("Regra de negócio violada: {Mensagem}", erro.Message);
        httpContext.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        await httpContext.Response.WriteAsJsonAsync(new ErroResponse(erro.Message), Opcoes, cancellationToken);
        return true;
    }
}
