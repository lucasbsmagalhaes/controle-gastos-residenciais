using System.ComponentModel.DataAnnotations;
using ControleGastos.Api.Models;

namespace ControleGastos.Api.DTOs;

/// <summary>
/// Dados de entrada para cadastro de uma nova transação.
/// </summary>
public class CriarTransacaoDto
{
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [MaxLength(300, ErrorMessage = "A descrição deve ter no máximo 300 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }

    // Nullable de propósito: assim, se o campo vier ausente no JSON, o model
    // binding falha a validação [Required] em vez de assumir silenciosamente
    // o valor 0 (Despesa) como padrão.
    [Required(ErrorMessage = "O tipo da transação é obrigatório (Despesa ou Receita).")]
    public TipoTransacao? Tipo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "É necessário informar o Id de uma pessoa válida.")]
    public int PessoaId { get; set; }
}
