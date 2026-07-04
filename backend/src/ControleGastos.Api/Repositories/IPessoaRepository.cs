using ControleGastos.Api.Models;

namespace ControleGastos.Api.Repositories;

public interface IPessoaRepository
{
    /// <summary>Lista todas as pessoas, já com suas transações carregadas (usado no cálculo de totais).</summary>
    Task<List<Pessoa>> ListarTodasAsync();

    /// <summary>Busca uma pessoa pelo Id, ou null se não existir.</summary>
    Task<Pessoa?> ObterPorIdAsync(int id);

    /// <summary>Verifica a existência de uma pessoa sem carregar a entidade inteira.</summary>
    Task<bool> ExisteAsync(int id);

    Task AdicionarAsync(Pessoa pessoa);

    /// <summary>
    /// Marca a pessoa para remoção. O EF Core + a constraint de FK no SQLite
    /// (ON DELETE CASCADE) garantem que as transações dela sejam apagadas juntas.
    /// </summary>
    void Remover(Pessoa pessoa);

    Task SalvarAsync();
}
