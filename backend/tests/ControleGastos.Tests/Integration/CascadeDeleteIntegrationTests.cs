using ControleGastos.Api.Data;
using ControleGastos.Api.Models;
using ControleGastos.Api.Repositories;
using ControleGastos.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ControleGastos.Tests.Integration;

/// <summary>
/// Testa o cascade delete (deletar pessoa apaga as transações dela) contra um
/// SQLite real, não mockado. Essa regra é garantida pela constraint
/// ON DELETE CASCADE no banco (ver AppDbContext), então um repositório
/// mockado não provaria nada aqui - só a exclusão em cascata pelo próprio
/// banco de dados prova que a constraint está correta.
/// </summary>
public class CascadeDeleteIntegrationTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly PessoaRepository _pessoaRepository;
    private readonly TransacaoRepository _transacaoRepository;
    private readonly PessoaService _pessoaService;

    public CascadeDeleteIntegrationTests()
    {
        // Conexão SQLite em memória: precisa ficar aberta durante todo o
        // teste, pois o banco ":memory:" é descartado ao fechar a conexão.
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();

        _pessoaRepository = new PessoaRepository(_context);
        _transacaoRepository = new TransacaoRepository(_context);
        _pessoaService = new PessoaService(_pessoaRepository);
    }

    [Fact]
    public async Task RemoverAsync_DeveApagarAsTransacoesDaPessoaRemovida()
    {
        // Arrange
        var pessoa = new Pessoa { Nome = "Ana", Idade = 30 };
        await _pessoaRepository.AdicionarAsync(pessoa);
        await _pessoaRepository.SalvarAsync();

        var transacao1 = new Transacao { Descricao = "Salário", Valor = 5000m, Tipo = TipoTransacao.Receita, PessoaId = pessoa.Id };
        var transacao2 = new Transacao { Descricao = "Aluguel", Valor = 1500m, Tipo = TipoTransacao.Despesa, PessoaId = pessoa.Id };
        await _transacaoRepository.AdicionarAsync(transacao1);
        await _transacaoRepository.AdicionarAsync(transacao2);
        await _transacaoRepository.SalvarAsync();

        // Act
        await _pessoaService.RemoverAsync(pessoa.Id);

        // Assert: a pessoa e as duas transações dela devem ter sumido do banco.
        var pessoasRestantes = await _context.Pessoas.AsNoTracking().ToListAsync();
        var transacoesRestantes = await _context.Transacoes.AsNoTracking().ToListAsync();

        Assert.Empty(pessoasRestantes);
        Assert.Empty(transacoesRestantes);
    }

    [Fact]
    public async Task RemoverAsync_NaoDeveAfetarTransacoesDeOutrasPessoas()
    {
        // Arrange: duas pessoas, cada uma com sua própria transação.
        var pessoaRemovida = new Pessoa { Nome = "Ana", Idade = 30 };
        var pessoaMantida = new Pessoa { Nome = "Carlos", Idade = 40 };
        await _pessoaRepository.AdicionarAsync(pessoaRemovida);
        await _pessoaRepository.AdicionarAsync(pessoaMantida);
        await _pessoaRepository.SalvarAsync();

        await _transacaoRepository.AdicionarAsync(new Transacao
        {
            Descricao = "Salário Ana", Valor = 5000m, Tipo = TipoTransacao.Receita, PessoaId = pessoaRemovida.Id
        });
        await _transacaoRepository.AdicionarAsync(new Transacao
        {
            Descricao = "Salário Carlos", Valor = 6000m, Tipo = TipoTransacao.Receita, PessoaId = pessoaMantida.Id
        });
        await _transacaoRepository.SalvarAsync();

        // Act
        await _pessoaService.RemoverAsync(pessoaRemovida.Id);

        // Assert: só a pessoa e a transação removidas devem ter sumido.
        var pessoasRestantes = await _context.Pessoas.AsNoTracking().ToListAsync();
        var transacoesRestantes = await _context.Transacoes.AsNoTracking().ToListAsync();

        var pessoaRestante = Assert.Single(pessoasRestantes);
        Assert.Equal(pessoaMantida.Id, pessoaRestante.Id);

        var transacaoRestante = Assert.Single(transacoesRestantes);
        Assert.Equal("Salário Carlos", transacaoRestante.Descricao);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
