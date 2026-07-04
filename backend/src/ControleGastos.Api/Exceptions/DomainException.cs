namespace ControleGastos.Api.Exceptions;

/// <summary>
/// Base para exceções de regras de negócio. Cada subtipo carrega o HTTP status
/// correto, para que um middleware único converta a exceção em resposta HTTP
/// sem precisar de try/catch espalhado pelos controllers.
/// </summary>
public abstract class DomainException : Exception
{
    public int StatusCode { get; }

    protected DomainException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}
