using System.Text.Json.Serialization;
using ControleGastos.Api.Data;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Middlewares;
using ControleGastos.Api.Repositories;
using ControleGastos.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

const string FrontendCorsPolicy = "FrontendCorsPolicy";

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serializa enums (ex.: TipoTransacao) como string no JSON ("Despesa"/"Receita")
        // em vez do valor numérico, deixando o contrato da API mais legível.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Substitui a resposta padrão (em inglês) de erro de validação do [ApiController]
// pelo mesmo formato { erro, detalhes } usado pelo ExceptionHandlingMiddleware,
// mantendo uma única forma de erro em toda a API.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = ConstruirRespostaDeValidacao;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Controle de Gastos Residenciais API",
        Version = "v1",
        Description = "API para cadastro de pessoas, transações financeiras e consulta de totais."
    });
});

// Banco SQLite via EF Core. O arquivo .db é criado na pasta de execução da API
// e persiste entre execuções (não é apagado ao fechar a aplicação).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories (acesso a dados) e Services (regras de negócio), registrados
// com tempo de vida Scoped para acompanhar o ciclo de vida do AppDbContext.
builder.Services.AddScoped<IPessoaRepository, PessoaRepository>();
builder.Services.AddScoped<ITransacaoRepository, TransacaoRepository>();
builder.Services.AddScoped<IPessoaService, PessoaService>();
builder.Services.AddScoped<ITransacaoService, TransacaoService>();
builder.Services.AddScoped<IRelatorioService, RelatorioService>();

// Permite que o front-end React (rodando em outra porta, ex.: Vite em localhost:5173)
// consuma a API durante o desenvolvimento.
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Aplica migrations pendentes automaticamente ao iniciar, garantindo que o
// banco SQLite exista e esteja no schema mais recente sem passo manual.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(FrontendCorsPolicy);

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Monta a resposta 400 de validação automática do [ApiController] no mesmo
// formato { erro, detalhes } usado pelo ExceptionHandlingMiddleware.
static IActionResult ConstruirRespostaDeValidacao(ActionContext context)
{
    var entradasComErro = context.ModelState
        .Where(par => par.Value?.Errors.Count > 0)
        .ToList();

    // Quando o corpo da requisição nem chega a ser desserializado (ex.: um
    // valor de enum desconhecido em "tipo"), o model binding soma ao erro
    // específico do campo (ex.: "$.tipo") um segundo erro genérico no próprio
    // parâmetro (ex.: "dto": "obrigatório"). Mantemos só o erro mais específico.
    var possuiErroDeCampo = entradasComErro.Any(par => par.Key.Contains('.'));
    if (possuiErroDeCampo)
    {
        entradasComErro = entradasComErro.Where(par => par.Key.Contains('.')).ToList();
    }

    var detalhes = entradasComErro.ToDictionary(
        par => par.Key.StartsWith("$.") ? par.Key[2..] : par.Key,
        par => par.Value!.Errors
            .Select(erro => TraduzirMensagemDeErro(par.Key, erro))
            .ToArray());

    var resposta = new ErroRespostaDto
    {
        Erro = "Dados inválidos. Verifique os campos informados.",
        Detalhes = detalhes
    };

    return new BadRequestObjectResult(resposta);
}

static string TraduzirMensagemDeErro(string chave, ModelError erro)
{
    // Chaves no formato "$.campo" vêm de falha ao desserializar o próprio JSON
    // (ex.: um valor de enum desconhecido em "tipo") e trazem mensagens
    // técnicas em inglês do runtime; trocamos por uma mensagem clara em
    // português. Erros de [Range]/[Required] etc. já vêm com ErrorMessage
    // localizado e passam direto.
    if (chave.StartsWith("$."))
    {
        var campo = chave[2..];
        return $"O valor informado para o campo '{campo}' é inválido.";
    }

    return erro.ErrorMessage;
}

// Torna a classe Program acessível ao projeto de testes (WebApplicationFactory<Program>).
public partial class Program { }
