using System.Text.Json;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Exceptions;

namespace ControleGastos.Api.Middlewares;

/// <summary>
/// Middleware global que converte exceções em respostas HTTP padronizadas,
/// evitando try/catch repetido em cada controller. Exceções de domínio
/// (<see cref="DomainException"/>) já carregam o status HTTP e a mensagem
/// correta; qualquer outra exceção não tratada vira 500 sem vazar detalhes
/// internos para o cliente.
/// </summary>
public class ExceptionHandlingMiddleware
{
    // camelCase para ficar idêntico ao formato que o restante da API já usa
    // (configurado em AddJsonOptions/AddControllers), já que aqui a resposta
    // é escrita manualmente e não passa pelo pipeline de serialização do MVC.
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (DomainException ex)
        {
            await EscreverRespostaDeErroAsync(context, ex.StatusCode, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado ao processar a requisição {Path}", context.Request.Path);
            await EscreverRespostaDeErroAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Ocorreu um erro inesperado ao processar a requisição.");
        }
    }

    private static Task EscreverRespostaDeErroAsync(HttpContext context, int statusCode, string mensagem)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var corpo = JsonSerializer.Serialize(new ErroRespostaDto { Erro = mensagem }, JsonOptions);
        return context.Response.WriteAsync(corpo);
    }
}
