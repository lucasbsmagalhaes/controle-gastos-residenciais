using ControleGastos.Api.DTOs;
using ControleGastos.Api.Exceptions;
using ControleGastos.Api.Models;
using ControleGastos.Api.Repositories;
using ControleGastos.Api.Services;
using Moq;
using Xunit;

namespace ControleGastos.Tests.Services;

public class PessoaServiceTests
{
    private readonly Mock<IPessoaRepository> _pessoaRepositoryMock = new();
    private readonly PessoaService _service;

    public PessoaServiceTests()
    {
        _service = new PessoaService(_pessoaRepositoryMock.Object);
    }

    [Fact]
    public async Task CriarAsync_DevePersistirEDevolverPessoaCriada()
    {
        // Arrange
        var dto = new CriarPessoaDto { Nome = "Ana", Idade = 30 };

        // Act
        var resultado = await _service.CriarAsync(dto);

        // Assert
        Assert.Equal("Ana", resultado.Nome);
        Assert.Equal(30, resultado.Idade);
        _pessoaRepositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Pessoa>()), Times.Once);
        _pessoaRepositoryMock.Verify(r => r.SalvarAsync(), Times.Once);
    }

    [Fact]
    public async Task ListarAsync_DeveRetornarTodasAsPessoasMapeadas()
    {
        // Arrange
        var pessoas = new List<Pessoa>
        {
            new() { Id = 1, Nome = "Ana", Idade = 30 },
            new() { Id = 2, Nome = "João", Idade = 15 }
        };
        _pessoaRepositoryMock.Setup(r => r.ListarTodasAsync()).ReturnsAsync(pessoas);

        // Act
        var resultado = await _service.ListarAsync();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, p => p.Nome == "Ana");
        Assert.Contains(resultado, p => p.Nome == "João");
    }

    [Fact]
    public async Task RemoverAsync_DeveLancarPessoaNaoEncontradaException_QuandoIdNaoExiste()
    {
        // Arrange
        _pessoaRepositoryMock.Setup(r => r.ObterPorIdAsync(999)).ReturnsAsync((Pessoa?)null);

        // Act & Assert
        await Assert.ThrowsAsync<PessoaNaoEncontradaException>(() => _service.RemoverAsync(999));

        _pessoaRepositoryMock.Verify(r => r.Remover(It.IsAny<Pessoa>()), Times.Never);
    }

    [Fact]
    public async Task RemoverAsync_DeveChamarRemoverESalvar_QuandoPessoaExiste()
    {
        // Arrange
        var pessoa = new Pessoa { Id = 1, Nome = "Ana", Idade = 30 };
        _pessoaRepositoryMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(pessoa);

        // Act
        await _service.RemoverAsync(1);

        // Assert: a responsabilidade de apagar as transações em cascata é do
        // banco (constraint ON DELETE CASCADE) - aqui só garantimos que o
        // service delega a remoção corretamente. O comportamento real de
        // cascade é validado em CascadeDeleteIntegrationTests.
        _pessoaRepositoryMock.Verify(r => r.Remover(pessoa), Times.Once);
        _pessoaRepositoryMock.Verify(r => r.SalvarAsync(), Times.Once);
    }
}
