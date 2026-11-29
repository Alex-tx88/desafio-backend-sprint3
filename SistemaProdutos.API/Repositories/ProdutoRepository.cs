using Microsoft.EntityFrameworkCore;
using SistemaProdutos.API.Data;
using SistemaProdutos.API.Models;

namespace SistemaProdutos.API.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _context;
    public ProdutoRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Produto>> GetAllAsync() =>
        await _context.Produtos.AsNoTracking().ToListAsync();

    public async Task<Produto?> GetByIdAsync(int id) =>
        await _context.Produtos.FindAsync(id);

    public async Task<Produto> AddAsync(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return produto;
    }

    public async Task UpdateAsync(Produto produto)
    {
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Produto produto)
    {
        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();
    }
}