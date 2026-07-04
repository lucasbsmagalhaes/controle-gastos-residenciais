using ControleGastos.Api.Models;

namespace ControleGastos.Api.Repositories;

public interface ITransacaoRepository
{
    Task<List<Transacao>> ListarTodasAsync();

    Task AdicionarAsync(Transacao transacao);

    Task SalvarAsync();
}
