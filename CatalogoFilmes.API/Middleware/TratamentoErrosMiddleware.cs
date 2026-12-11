using CatalogoFilmes.Application.Exceptions;
using CatalogoFilmes.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoFilmes.API.Middleware;

/// <summary>Converte exceções de negócio em respostas HTTP padronizadas (ProblemDetails).</summary>
public class TratamentoErrosMiddleware(RequestDelegate next, ILogger<TratamentoErrosMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var (status, titulo) = ex switch
            {
                ValidacaoDominioException => (StatusCodes.Status400BadRequest, "Dados inválidos"),
                FilmeNaoEncontradoException => (StatusCodes.Status404NotFound, "Filme não encontrado"),
                FilmeDuplicadoException => (StatusCodes.Status409Conflict, "Filme duplicado"),
                _ => (StatusCodes.Status500InternalServerError, "Erro interno do servidor")
            };

            if (status == StatusCodes.Status500InternalServerError)
                logger.LogError(ex, "Erro não tratado");

            var problema = new ProblemDetails
            {
                Status = status,
                Title = titulo,
                Detail = status == StatusCodes.Status500InternalServerError ? null : ex.Message
            };

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(problema);
        }
    }
}
