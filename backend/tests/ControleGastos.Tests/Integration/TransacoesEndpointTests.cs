using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ControleGastos.Api.DTOs;
using Xunit;

namespace ControleGastos.Tests.Integration;

/// <summary>
/// Testes de ponta a ponta via HTTP: sobem a aplicação real (com middleware,
/// DI e controllers) para confirmar que as regras de negócio são realmente
/// aplicadas na borda da API, não só nas classes de Service isoladas.
/// Cada teste usa sua própria fábrica/instância de banco em memória, então
/// não há dados compartilhados entre eles.
/// </summary>
public class TransacoesEndpointTests : IDisposable
{
    // Espelha a configuração de JSON da API (Program.cs): camelCase + enum
    // como string, necessário para desserializar TransacaoDto (campo Tipo).
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly ApiWebApplicationFactory _factory = new();
    private readonly HttpClient _client;

    public TransacoesEndpointTests()
    {
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task PostTransacao_DeveRetornar400_QuandoMenorDeIdadeTentaCadastrarReceita()
    {
        // Arrange: cria uma pessoa menor de idade via API.
        var respostaPessoa = await _client.PostAsJsonAsync("/api/pessoas", new { nome = "João", idade = 15 });
        respostaPessoa.EnsureSuccessStatusCode();
        var pessoaCriada = await respostaPessoa.Content.ReadFromJsonAsync<PessoaDto>();

        // Act
        var resposta = await _client.PostAsJsonAsync("/api/transacoes", new
        {
            descricao = "Mesada",
            valor = 100,
            tipo = "Receita",
            pessoaId = pessoaCriada!.Id
        });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var erro = await resposta.Content.ReadFromJsonAsync<ErroRespostaDto>();
        Assert.Contains("menor de idade", erro!.Erro, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task PostTransacao_DevePermitirDespesaParaMenorDeIdade()
    {
        // Arrange
        var respostaPessoa = await _client.PostAsJsonAsync("/api/pessoas", new { nome = "João", idade = 15 });
        var pessoaCriada = await respostaPessoa.Content.ReadFromJsonAsync<PessoaDto>();

        // Act
        var resposta = await _client.PostAsJsonAsync("/api/transacoes", new
        {
            descricao = "Lanche",
            valor = 20,
            tipo = "Despesa",
            pessoaId = pessoaCriada!.Id
        });

        // Assert
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
    }

    [Fact]
    public async Task PostTransacao_DeveRetornar404_QuandoPessoaNaoExiste()
    {
        // Act
        var resposta = await _client.PostAsJsonAsync("/api/transacoes", new
        {
            descricao = "Teste",
            valor = 10,
            tipo = "Despesa",
            pessoaId = 99999
        });

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task DeletePessoa_DeveRemoverTransacoesEmCascata_ViaApi()
    {
        // Arrange: pessoa adulta com uma transação.
        var respostaPessoa = await _client.PostAsJsonAsync("/api/pessoas", new { nome = "Ana", idade = 30 });
        var pessoaCriada = await respostaPessoa.Content.ReadFromJsonAsync<PessoaDto>();

        await _client.PostAsJsonAsync("/api/transacoes", new
        {
            descricao = "Salário",
            valor = 5000,
            tipo = "Receita",
            pessoaId = pessoaCriada!.Id
        });

        // Act
        var respostaDelete = await _client.DeleteAsync($"/api/pessoas/{pessoaCriada.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, respostaDelete.StatusCode);

        var transacoesRestantes = await _client.GetFromJsonAsync<List<TransacaoDto>>("/api/transacoes", JsonOptions);
        Assert.DoesNotContain(transacoesRestantes!, t => t.PessoaId == pessoaCriada.Id);
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }
}
