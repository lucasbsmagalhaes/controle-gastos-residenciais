namespace ControleGastos.Api.DTOs;

/// <summary>
/// Resposta da consulta de totais: totais por pessoa mais o total geral consolidado.
/// </summary>
public class RelatorioGeralDto
{
    public List<TotalPessoaDto> Pessoas { get; set; } = new();

    public decimal TotalReceitas { get; set; }

    public decimal TotalDespesas { get; set; }

    public decimal SaldoGeral { get; set; }
}
