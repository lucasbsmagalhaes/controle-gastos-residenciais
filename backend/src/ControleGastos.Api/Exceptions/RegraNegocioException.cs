using Microsoft.AspNetCore.Http;

namespace ControleGastos.Api.Exceptions;

/// <summary>
/// Lançada quando uma operação viola uma regra de negócio (ex.: menor de idade
/// tentando cadastrar receita). Mapeada para HTTP 400.
/// </summary>
public class RegraNegocioException : DomainException
{
    public RegraNegocioException(string message) : base(message, StatusCodes.Status400BadRequest)
    {
    }
}
