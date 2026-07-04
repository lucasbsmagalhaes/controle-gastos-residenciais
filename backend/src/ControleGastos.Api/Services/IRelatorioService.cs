using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Services;

public interface IRelatorioService
{
    /// <summary>Calcula totais de receitas, despesas e saldo por pessoa e o total geral.</summary>
    Task<RelatorioGeralDto> ObterTotaisAsync();
}
