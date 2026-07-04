namespace ControleGastos.Api.Models;

/// <summary>
/// Representa uma pessoa do agregado familiar cadastrada no sistema.
/// </summary>
public class Pessoa
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public int Idade { get; set; }

    /// <summary>
    /// Transações associadas a esta pessoa. O relacionamento é configurado no
    /// AppDbContext com DeleteBehavior.Cascade: ao remover a pessoa, todas as
    /// transações dela são removidas junto (regra de negócio).
    /// </summary>
    public List<Transacao> Transacoes { get; set; } = new();

    /// <summary>
    /// Regra de negócio central do sistema: pessoas menores de 18 anos só podem
    /// ter transações do tipo Despesa cadastradas (nunca Receita).
    /// </summary>
    public bool EhMenorDeIdade => Idade < 18;
}
