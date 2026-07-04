using ControleGastos.Api.Models;
using ControleGastos.Api.Repositories;
using ControleGastos.Api.Services;
using Moq;
using Xunit;

namespace ControleGastos.Tests.Services;

public class RelatorioServiceTests
{
    private readonly Mock<IPessoaRepository> _pessoaRepositoryMock = new();
    private readonly RelatorioService _service;

    public RelatorioServiceTests()
    {
        _service = new RelatorioService(_pessoaRepositoryMock.Object);
    }

    [Fact]
    public async Task ObterTotaisAsync_DeveCalcularReceitasDespesasESaldoPorPessoaEGeral()
    {
        // Arrange
        var pessoas = new List<Pessoa>
        {
            new()
            {
                Id = 1,
                Nome = "Ana",
                Idade = 30,
                Transacoes = new List<Transacao>
                {
                    new() { Id = 1, Descricao = "Salário", Valor = 5000m, Tipo = TipoTransacao.Receita, PessoaId = 1 },
                    new() { Id = 2, Descricao = "Aluguel", Valor = 1500m, Tipo = TipoTransacao.Despesa, PessoaId = 1 }
                }
            },
            new()
            {
                Id = 2,
                Nome = "João",
                Idade = 15,
                Transacoes = new List<Transacao>
                {
                    new() { Id = 3, Descricao = "Lanche", Valor = 20m, Tipo = TipoTransacao.Despesa, PessoaId = 2 }
                }
            }
        };
        _pessoaRepositoryMock.Setup(r => r.ListarTodasAsync()).ReturnsAsync(pessoas);

        // Act
        var resultado = await _service.ObterTotaisAsync();

        // Assert - totais da Ana
        var totaisAna = resultado.Pessoas.Single(p => p.PessoaId == 1);
        Assert.Equal(5000m, totaisAna.TotalReceitas);
        Assert.Equal(1500m, totaisAna.TotalDespesas);
        Assert.Equal(3500m, totaisAna.Saldo);

        // Assert - totais do João (sem receitas)
        var totaisJoao = resultado.Pessoas.Single(p => p.PessoaId == 2);
        Assert.Equal(0m, totaisJoao.TotalReceitas);
        Assert.Equal(20m, totaisJoao.TotalDespesas);
        Assert.Equal(-20m, totaisJoao.Saldo);

        // Assert - total geral
        Assert.Equal(5000m, resultado.TotalReceitas);
        Assert.Equal(1520m, resultado.TotalDespesas);
        Assert.Equal(3480m, resultado.SaldoGeral);
    }

    [Fact]
    public async Task ObterTotaisAsync_DeveRetornarZerado_QuandoPessoaNaoTemTransacoes()
    {
        // Arrange
        var pessoas = new List<Pessoa>
        {
            new() { Id = 1, Nome = "Ana", Idade = 30, Transacoes = new List<Transacao>() }
        };
        _pessoaRepositoryMock.Setup(r => r.ListarTodasAsync()).ReturnsAsync(pessoas);

        // Act
        var resultado = await _service.ObterTotaisAsync();

        // Assert
        var totaisAna = resultado.Pessoas.Single();
        Assert.Equal(0m, totaisAna.TotalReceitas);
        Assert.Equal(0m, totaisAna.TotalDespesas);
        Assert.Equal(0m, totaisAna.Saldo);
        Assert.Equal(0m, resultado.SaldoGeral);
    }

    [Fact]
    public async Task ObterTotaisAsync_DeveRetornarListaVazia_QuandoNaoHaPessoasCadastradas()
    {
        // Arrange
        _pessoaRepositoryMock.Setup(r => r.ListarTodasAsync()).ReturnsAsync(new List<Pessoa>());

        // Act
        var resultado = await _service.ObterTotaisAsync();

        // Assert
        Assert.Empty(resultado.Pessoas);
        Assert.Equal(0m, resultado.TotalReceitas);
        Assert.Equal(0m, resultado.TotalDespesas);
        Assert.Equal(0m, resultado.SaldoGeral);
    }
}
