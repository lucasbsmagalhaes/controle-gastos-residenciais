using ControleGastos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Data;

/// <summary>
/// Contexto do Entity Framework Core para o banco SQLite da aplicação.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Pessoa> Pessoas => Set<Pessoa>();

    public DbSet<Transacao> Transacoes => Set<Transacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pessoa>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(p => p.Idade)
                .IsRequired();

            // Propriedade calculada (não mapeada como coluna no banco).
            entity.Ignore(p => p.EhMenorDeIdade);
        });

        modelBuilder.Entity<Transacao>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Descricao)
                .IsRequired()
                .HasMaxLength(300);
            entity.Property(t => t.Valor)
                .IsRequired()
                .HasPrecision(18, 2);

            // Enum persistido como texto no banco (mais legível que 0/1 ao inspecionar o .db).
            entity.Property(t => t.Tipo)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            // Regra crítica: ao deletar uma Pessoa, todas as suas Transacoes são
            // apagadas em cascata pelo próprio banco de dados.
            entity.HasOne(t => t.Pessoa)
                .WithMany(p => p.Transacoes)
                .HasForeignKey(t => t.PessoaId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });
    }
}
