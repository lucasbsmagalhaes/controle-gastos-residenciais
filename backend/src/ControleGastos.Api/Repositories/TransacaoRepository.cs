using ControleGastos.Api.Data;
using ControleGastos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Repositories;

public class TransacaoRepository : ITransacaoRepository
{
    private readonly AppDbContext _context;

    public TransacaoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Transacao>> ListarTodasAsync() =>
        await _context.Transacoes
            .AsNoTracking()
            .ToListAsync();

    public async Task AdicionarAsync(Transacao transacao) =>
        await _context.Transacoes.AddAsync(transacao);

    public async Task SalvarAsync() =>
        await _context.SaveChangesAsync();
}
