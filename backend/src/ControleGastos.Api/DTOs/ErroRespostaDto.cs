namespace ControleGastos.Api.DTOs;

/// <summary>
/// Formato único de resposta de erro da API, usado tanto pelas exceções de
/// domínio quanto pelas falhas de validação do model binding, para que o
/// front-end sempre encontre a mensagem no mesmo campo ("erro").
/// </summary>
public class ErroRespostaDto
{
    public string Erro { get; set; } = string.Empty;

    /// <summary>Erros de validação por campo, preenchido apenas quando aplicável.</summary>
    public IDictionary<string, string[]>? Detalhes { get; set; }
}
