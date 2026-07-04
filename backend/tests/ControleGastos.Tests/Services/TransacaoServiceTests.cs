using ControleGastos.Api.DTOs;
using ControleGastos.Api.Exceptions;
using ControleGastos.Api.Models;
using ControleGastos.Api.Repositories;
using ControleGastos.Api.Services;
using Moq;
using Xunit;

namespace ControleGastos.Tests.Services;

/// <summary>
/// Testes da regra de negócio mais crítica do sistema: pessoa menor de idade
/// só pode ter transações do tipo Despesa, e toda transação exige uma pessoa
/// existente. Repositórios são mockados: o objetivo aqui é isolar a regra de
/// negócio em si (o comportamento de cascade delete/constraints do banco real
/// é coberto separadamente pelos testes de integração).
/// </summary>
public class TransacaoServiceTests
{
    private readonly Mock<ITransacaoRepository> _transacaoRepositoryMock = new();
    private readonly Mock<IPessoaRepository> _pessoaRepositoryMock = new();
    private readonly TransacaoService _service;

    public TransacaoServiceTests()
    {
        _service = new TransacaoService(_transacaoRepositoryMock.Object, _pessoaRepositoryMock.Object);
    }

    [Fact]
    public async Task CriarAsync_DeveLancarRegraNegocioException_QuandoMenorDeIdadeTentaCadastrarReceita()
    {
        // Arrange
        var pessoaMenorDeIdade = new Pessoa { Id = 1, Nome = "João", Idade = 15 };
        _pessoaRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(pessoaMenorDeIdade);

        var dto = new CriarTransacaoDto
        {
            Descricao = "Mesada",
            Valor = 100,
            Tipo = TipoTransacao.Receita,
            PessoaId = 1
        };

        // Act & Assert
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.CriarAsync(dto));

        // A transação não pode ter sido persistida.
        _transacaoRepositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Transacao>()), Times.Never);
        _transacaoRepositoryMock.Verify(r => r.SalvarAsync(), Times.Never);
    }

    [Fact]
    public async Task CriarAsync_DevePermitirDespesaParaMenorDeIdade()
    {
        // Arrange: garante que a regra bloqueia apenas Receita, não Despesa.
        var pessoaMenorDeIdade = new Pessoa { Id = 1, Nome = "João", Idade = 15 };
        _pessoaRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(pessoaMenorDeIdade);

        var dto = new CriarTransacaoDto
        {
            Descricao = "Lanche",
            Valor = 20,
            Tipo = TipoTransacao.Despesa,
            PessoaId = 1
        };

        // Act
        var resultado = await _service.CriarAsync(dto);

        // Assert
        Assert.Equal(TipoTransacao.Despesa, resultado.Tipo);
        _transacaoRepositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Transacao>()), Times.Once);
        _transacaoRepositoryMock.Verify(r => r.SalvarAsync(), Times.Once);
    }

    [Fact]
    public async Task CriarAsync_DevePermitirReceitaParaPessoaMaiorDeIdade()
    {
        // Arrange
        var pessoaAdulta = new Pessoa { Id = 2, Nome = "Ana", Idade = 30 };
        _pessoaRepositoryMock.Setup(r => r.ObterPorIdAsync(2)).ReturnsAsync(pessoaAdulta);

        var dto = new CriarTransacaoDto
        {
            Descricao = "Salário",
            Valor = 5000,
            Tipo = TipoTransacao.Receita,
            PessoaId = 2
        };

        // Act
        var resultado = await _service.CriarAsync(dto);

        // Assert
        Assert.Equal(TipoTransacao.Receita, resultado.Tipo);
        Assert.Equal(5000, resultado.Valor);
    }

    [Fact]
    public async Task CriarAsync_DeveLancarPessoaNaoEncontradaException_QuandoPessoaIdNaoExiste()
    {
        // Arrange
        _pessoaRepositoryMock.Setup(r => r.ObterPorIdAsync(It.IsAny<int>())).ReturnsAsync((Pessoa?)null);

        var dto = new CriarTransacaoDto
        {
            Descricao = "Teste",
            Valor = 10,
            Tipo = TipoTransacao.Despesa,
            PessoaId = 999
        };

        // Act & Assert
        await Assert.ThrowsAsync<PessoaNaoEncontradaException>(() => _service.CriarAsync(dto));

        _transacaoRepositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Transacao>()), Times.Never);
    }

    [Fact]
    public async Task ListarAsync_DeveRetornarTodasAsTransacoesMapeadas()
    {
        // Arrange
        var transacoes = new List<Transacao>
        {
            new() { Id = 1, Descricao = "Salário", Valor = 5000, Tipo = TipoTransacao.Receita, PessoaId = 1 },
            new() { Id = 2, Descricao = "Aluguel", Valor = 1500, Tipo = TipoTransacao.Despesa, PessoaId = 1 }
        };
        _transacaoRepositoryMock.Setup(r => r.ListarTodasAsync()).ReturnsAsync(transacoes);

        // Act
        var resultado = await _service.ListarAsync();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Equal("Salário", resultado[0].Descricao);
    }
}
