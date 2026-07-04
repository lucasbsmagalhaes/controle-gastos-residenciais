using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Services;

public interface ITransacaoService
{
    /// <exception cref="ControleGastos.Api.Exceptions.PessoaNaoEncontradaException">
    /// Lançada se PessoaId não corresponder a uma pessoa existente.
    /// </exception>
    /// <exception cref="ControleGastos.Api.Exceptions.RegraNegocioException">
    /// Lançada se a pessoa for menor de idade e a transação for do tipo Receita.
    /// </exception>
    Task<TransacaoDto> CriarAsync(CriarTransacaoDto dto);

    Task<List<TransacaoDto>> ListarAsync();
}
