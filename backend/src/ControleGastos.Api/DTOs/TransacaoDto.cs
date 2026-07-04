using ControleGastos.Api.Models;

namespace ControleGastos.Api.DTOs;

/// <summary>
/// Representação de uma Transação retornada pela API.
/// </summary>
public class TransacaoDto
{
    public int Id { get; set; }

    public string Descricao { get; set; } = string.Empty;

    public decimal Valor { get; set; }

    public TipoTransacao Tipo { get; set; }

    public int PessoaId { get; set; }
}
