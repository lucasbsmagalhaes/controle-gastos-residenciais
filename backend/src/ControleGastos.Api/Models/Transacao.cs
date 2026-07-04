namespace ControleGastos.Api.Models;

/// <summary>
/// Representa uma transação financeira (despesa ou receita) de uma pessoa.
/// Transações não podem ser editadas ou removidas após criadas (somente criação e listagem).
/// </summary>
public class Transacao
{
    public int Id { get; set; }

    public string Descricao { get; set; } = string.Empty;

    /// <summary>
    /// Valor monetário da transação. Usa decimal (não double/float) para evitar
    /// erros de arredondamento em cálculos financeiros.
    /// </summary>
    public decimal Valor { get; set; }

    public TipoTransacao Tipo { get; set; }

    public int PessoaId { get; set; }

    public Pessoa? Pessoa { get; set; }
}
