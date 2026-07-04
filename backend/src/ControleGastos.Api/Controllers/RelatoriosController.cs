using ControleGastos.Api.DTOs;
using ControleGastos.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.Api.Controllers;

/// <summary>
/// Consulta de totais: receitas, despesas e saldo por pessoa, além do total geral.
/// </summary>
[ApiController]
[Route("api/relatorios")]
public class RelatoriosController : ControllerBase
{
    private readonly IRelatorioService _relatorioService;

    public RelatoriosController(IRelatorioService relatorioService)
    {
        _relatorioService = relatorioService;
    }

    /// <summary>Retorna os totais de cada pessoa e o total geral consolidado.</summary>
    [HttpGet("totais")]
    [ProducesResponseType(typeof(RelatorioGeralDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RelatorioGeralDto>> ObterTotais()
    {
        var totais = await _relatorioService.ObterTotaisAsync();
        return Ok(totais);
    }
}
