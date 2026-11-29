using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaProdutos.API.DTOs;
using SistemaProdutos.API.Services;

namespace SistemaProdutos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoService _service;
    public ProdutosController(ProdutoService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.ListarTodosAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var produto = await _service.ObterPorIdAsync(id);
        return produto == null ? NotFound(new { mensagem = "Produto não encontrado." }) : Ok(produto);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProdutoCreateDTO dto)
    {
        var criado = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProdutoUpdateDTO dto)
    {
        var atualizado = await _service.AtualizarAsync(id, dto);
        return atualizado ? NoContent() : NotFound(new { mensagem = "Produto não encontrado." });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var removido = await _service.DeletarAsync(id);
        return removido ? NoContent() : NotFound(new { mensagem = "Produto não encontrado." });
    }
}