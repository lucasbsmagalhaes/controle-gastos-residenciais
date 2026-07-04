using ControleGastos.Api.DTOs;
using ControleGastos.Api.Exceptions;
using ControleGastos.Api.Models;
using ControleGastos.Api.Repositories;

namespace ControleGastos.Api.Services;

public class TransacaoService : ITransacaoService
{
    private readonly ITransacaoRepository _transacaoRepository;
    private readonly IPessoaRepository _pessoaRepository;

    public TransacaoService(ITransacaoRepository transacaoRepository, IPessoaRepository pessoaRepository)
    {
        _transacaoRepository = transacaoRepository;
        _pessoaRepository = pessoaRepository;
    }

    public async Task<TransacaoDto> CriarAsync(CriarTransacaoDto dto)
    {
        var pessoa = await _pessoaRepository.ObterPorIdAsync(dto.PessoaId)
            ?? throw new PessoaNaoEncontradaException(dto.PessoaId);

        // Regra de negócio crítica: pessoa menor de 18 anos só pode ter
        // transações do tipo Despesa. Receita é bloqueada com erro claro.
        if (pessoa.EhMenorDeIdade && dto.Tipo == TipoTransacao.Receita)
        {
            throw new RegraNegocioException(
                $"A pessoa '{pessoa.Nome}' é menor de idade ({pessoa.Idade} anos) e não pode " +
                "cadastrar transações do tipo Receita. Apenas Despesa é permitida.");
        }

        var transacao = new Transacao
        {
            Descricao = dto.Descricao.Trim(),
            Valor = dto.Valor,
            Tipo = dto.Tipo!.Value,
            PessoaId = dto.PessoaId
        };

        await _transacaoRepository.AdicionarAsync(transacao);
        await _transacaoRepository.SalvarAsync();

        return MapearParaDto(transacao);
    }

    public async Task<List<TransacaoDto>> ListarAsync()
    {
        var transacoes = await _transacaoRepository.ListarTodasAsync();
        return transacoes.Select(MapearParaDto).ToList();
    }

    private static TransacaoDto MapearParaDto(Transacao transacao) => new()
    {
        Id = transacao.Id,
        Descricao = transacao.Descricao,
        Valor = transacao.Valor,
        Tipo = transacao.Tipo,
        PessoaId = transacao.PessoaId
    };
}
