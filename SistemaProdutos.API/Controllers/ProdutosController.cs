using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaProdutos.API.DTOs;
using SistemaProdutos.API.Services;

namespace SistemaProdutos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class ProdutosController : ControllerBase
    {
        private readonly ProdutoService _service;

        public ProdutosController(ProdutoService service)
        {
            _service = service;
        }

        /// <summary>Lista todos os produtos cadastrados.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProdutoResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponseDTO), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ListarTodos() => Ok(await _service.ListarTodosAsync());

        /// <summary>Obtém um produto específico pelo ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProdutoResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponseDTO), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var produto = await _service.ObterPorIdAsync(id);
            if (produto == null)
                return NotFound(new ErroResponseDTO { Status = 404, Mensagem = "Produto não encontrado." });

            return Ok(produto);
        }

        /// <summary>Cadastra um novo produto (apenas Admin).</summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ProdutoResponseDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErroResponseDTO), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroResponseDTO), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Criar([FromBody] ProdutoCreateDTO dto)
        {
            var criado = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }

        /// <summary>Atualiza os dados de um produto existente (apenas Admin).</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErroResponseDTO), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroResponseDTO), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErroResponseDTO), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Atualizar(int id, [FromBody] ProdutoUpdateDTO dto)
        {
            var atualizado = await _service.AtualizarAsync(id, dto);
            if (!atualizado)
                return NotFound(new ErroResponseDTO { Status = 404, Mensagem = "Produto não encontrado." });

            return NoContent();
        }

        /// <summary>Remove um produto pelo ID (apenas Admin).</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErroResponseDTO), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErroResponseDTO), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Remover(int id)
        {
            var removido = await _service.DeletarAsync(id);
            if (!removido)
                return NotFound(new ErroResponseDTO { Status = 404, Mensagem = "Produto não encontrado." });

            return NoContent();
        }
    }
}