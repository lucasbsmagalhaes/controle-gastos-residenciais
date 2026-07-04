namespace ControleGastos.Api.Models;

/// <summary>
/// Tipo de uma transação financeira.
/// Serializado como string no JSON (ver Program.cs) para deixar a API mais legível.
/// </summary>
public enum TipoTransacao
{
    Despesa = 0,
    Receita = 1
}
