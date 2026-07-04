using ControleGastos.Api.DTOs;
using ControleGastos.Api.Exceptions;
using ControleGastos.Api.Models;
using ControleGastos.Api.Repositories;

namespace ControleGastos.Api.Services;

public class PessoaService : IPessoaService
{
    private readonly IPessoaRepository _pessoaRepository;

    public PessoaService(IPessoaRepository pessoaRepository)
    {
        _pessoaRepository = pessoaRepository;
    }

    public async Task<PessoaDto> CriarAsync(CriarPessoaDto dto)
    {
        var pessoa = new Pessoa
        {
            Nome = dto.Nome.Trim(),
            Idade = dto.Idade
        };

        await _pessoaRepository.AdicionarAsync(pessoa);
        await _pessoaRepository.SalvarAsync();

        return MapearParaDto(pessoa);
    }

    public async Task<List<PessoaDto>> ListarAsync()
    {
        var pessoas = await _pessoaRepository.ListarTodasAsync();
        return pessoas.Select(MapearParaDto).ToList();
    }

    public async Task RemoverAsync(int id)
    {
        var pessoa = await _pessoaRepository.ObterPorIdAsync(id)
            ?? throw new PessoaNaoEncontradaException(id);

        // A remoção em cascata das transações da pessoa é garantida pela
        // constraint ON DELETE CASCADE configurada no AppDbContext/migration.
        _pessoaRepository.Remover(pessoa);
        await _pessoaRepository.SalvarAsync();
    }

    private static PessoaDto MapearParaDto(Pessoa pessoa) => new()
    {
        Id = pessoa.Id,
        Nome = pessoa.Nome,
        Idade = pessoa.Idade
    };
}
