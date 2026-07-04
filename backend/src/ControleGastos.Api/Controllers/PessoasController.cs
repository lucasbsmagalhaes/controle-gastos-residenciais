using ControleGastos.Api.DTOs;
using ControleGastos.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.Api.Controllers;

/// <summary>
/// Cadastro de pessoas: criar, listar e deletar (a exclusão apaga também
/// as transações da pessoa, ver PessoaService.RemoverAsync).
/// </summary>
[ApiController]
[Route("api/pessoas")]
public class PessoasController : ControllerBase
{
    private readonly IPessoaService _pessoaService;

    public PessoasController(IPessoaService pessoaService)
    {
        _pessoaService = pessoaService;
    }

    /// <summary>Cadastra uma nova pessoa.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PessoaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroRespostaDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PessoaDto>> Criar([FromBody] CriarPessoaDto dto)
    {
        var pessoaCriada = await _pessoaService.CriarAsync(dto);
        return StatusCode(StatusCodes.Status201Created, pessoaCriada);
    }

    /// <summary>Lista todas as pessoas cadastradas.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<PessoaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PessoaDto>>> Listar()
    {
        var pessoas = await _pessoaService.ListarAsync();
        return Ok(pessoas);
    }

    /// <summary>Remove uma pessoa e, em cascata, todas as suas transações.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErroRespostaDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover([FromRoute] int id)
    {
        await _pessoaService.RemoverAsync(id);
        return NoContent();
    }
}
