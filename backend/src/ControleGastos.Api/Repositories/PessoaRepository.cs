using ControleGastos.Api.Data;
using ControleGastos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Repositories;

public class PessoaRepository : IPessoaRepository
{
    private readonly AppDbContext _context;

    public PessoaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Pessoa>> ListarTodasAsync() =>
        await _context.Pessoas
            .Include(p => p.Transacoes)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Pessoa?> ObterPorIdAsync(int id) =>
        await _context.Pessoas.FindAsync(id);

    public async Task<bool> ExisteAsync(int id) =>
        await _context.Pessoas.AnyAsync(p => p.Id == id);

    public async Task AdicionarAsync(Pessoa pessoa) =>
        await _context.Pessoas.AddAsync(pessoa);

    public void Remover(Pessoa pessoa) =>
        _context.Pessoas.Remove(pessoa);

    public async Task SalvarAsync() =>
        await _context.SaveChangesAsync();
}
