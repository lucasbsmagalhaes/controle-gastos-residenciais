using Microsoft.AspNetCore.Http;

namespace ControleGastos.Api.Exceptions;

/// <summary>
/// Lançada quando uma operação referencia um Id de Pessoa que não existe no banco.
/// Mapeada para HTTP 404.
/// </summary>
public class PessoaNaoEncontradaException : DomainException
{
    public PessoaNaoEncontradaException(int pessoaId)
        : base($"Pessoa com Id {pessoaId} não foi encontrada.", StatusCodes.Status404NotFound)
    {
    }
}
