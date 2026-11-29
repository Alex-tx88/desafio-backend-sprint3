using SistemaProdutos.API.DTOs;
using SistemaProdutos.API.Models;
using SistemaProdutos.API.Repositories;

namespace SistemaProdutos.API.Services;

public class ProdutoService
{
    private readonly IProdutoRepository _repo;
    public ProdutoService(IProdutoRepository repo) => _repo = repo;

    public async Task<IEnumerable<ProdutoResponseDTO>> ListarTodosAsync()
    {
        var produtos = await _repo.GetAllAsync();
        return produtos.Select(p => new ProdutoResponseDTO(p.Id, p.Nome, p.Descricao, p.Preco, p.Estoque));
    }

    public async Task<ProdutoResponseDTO?> ObterPorIdAsync(int id)
    {
        var p = await _repo.GetByIdAsync(id);
        return p == null ? null : new ProdutoResponseDTO(p.Id, p.Nome, p.Descricao, p.Preco, p.Estoque);
    }

    public async Task<ProdutoResponseDTO> CriarAsync(ProdutoCreateDTO dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            Estoque = dto.Estoque
        };
        var criado = await _repo.AddAsync(produto);
        return new ProdutoResponseDTO(criado.Id, criado.Nome, criado.Descricao, criado.Preco, criado.Estoque);
    }

    public async Task<bool> AtualizarAsync(int id, ProdutoUpdateDTO dto)
    {
        var existente = await _repo.GetByIdAsync(id);
        if (existente == null) return false;

        existente.Nome = dto.Nome;
        existente.Descricao = dto.Descricao;
        existente.Preco = dto.Preco;
        existente.Estoque = dto.Estoque;

        await _repo.UpdateAsync(existente);
        return true;
    }

    public async Task<bool> DeletarAsync(int id)
    {
        var existente = await _repo.GetByIdAsync(id);
        if (existente == null) return false;

        await _repo.DeleteAsync(existente);
        return true;
    }
}