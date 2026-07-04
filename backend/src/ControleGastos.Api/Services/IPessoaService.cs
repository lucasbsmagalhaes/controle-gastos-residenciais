using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Services;

public interface IPessoaService
{
    Task<PessoaDto> CriarAsync(CriarPessoaDto dto);

    Task<List<PessoaDto>> ListarAsync();

    /// <exception cref="ControleGastos.Api.Exceptions.PessoaNaoEncontradaException">
    /// Lançada se o Id informado não corresponder a uma pessoa existente.
    /// </exception>
    Task RemoverAsync(int id);
}
