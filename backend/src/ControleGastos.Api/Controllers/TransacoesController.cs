using ControleGastos.Api.DTOs;
using ControleGastos.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.Api.Controllers;

/// <summary>
/// Cadastro de transações financeiras: apenas criar e listar (sem edição/deleção,
/// conforme regra de negócio).
/// </summary>
[ApiController]
[Route("api/transacoes")]
public class TransacoesController : ControllerBase
{
    private readonly ITransacaoService _transacaoService;

    public TransacoesController(ITransacaoService transacaoService)
    {
        _transacaoService = transacaoService;
    }

    /// <summary>
    /// Cadastra uma nova transação. Bloqueia com 400 se a pessoa for menor de
    /// idade e o tipo for Receita, e com 404 se a PessoaId não existir.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TransacaoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroRespostaDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErroRespostaDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransacaoDto>> Criar([FromBody] CriarTransacaoDto dto)
    {
        var transacaoCriada = await _transacaoService.CriarAsync(dto);
        return StatusCode(StatusCodes.Status201Created, transacaoCriada);
    }

    /// <summary>Lista todas as transações cadastradas.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TransacaoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TransacaoDto>>> Listar()
    {
        var transacoes = await _transacaoService.ListarAsync();
        return Ok(transacoes);
    }
}
