namespace ControleGastos.Api.DTOs;

/// <summary>
/// Representação de uma Pessoa retornada pela API.
/// </summary>
public class PessoaDto
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public int Idade { get; set; }
}
