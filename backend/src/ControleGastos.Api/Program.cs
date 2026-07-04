using System.Text.Json.Serialization;
using ControleGastos.Api.Data;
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

// Torna a classe Program acessível ao projeto de testes (WebApplicationFactory<Program>).
public partial class Program { }
