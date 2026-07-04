namespace ControleGastos.Api.DTOs;

/// <summary>
/// Totais consolidados (receitas, despesas e saldo) de uma única pessoa.
/// </summary>
public class TotalPessoaDto
{
    public int PessoaId { get; set; }

    public string Nome { get; set; } = string.Empty;

    public decimal TotalReceitas { get; set; }

    public decimal TotalDespesas { get; set; }

    public decimal Saldo { get; set; }
}
