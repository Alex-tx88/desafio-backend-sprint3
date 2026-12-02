using Microsoft.AspNetCore.Mvc;
using SistemaProdutos.API.DTOs;
using SistemaProdutos.API.Services;

namespace SistemaProdutos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        /// <summary>Registra um novo usuário com perfil padrão (User).</summary>
        [HttpPost("registrar")]
        [ProducesResponseType(typeof(AuthResponseDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErroResponseDTO), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Registrar([FromBody] RegistroDTO dto)
        {
            var resultado = await _authService.RegistrarAsync(dto);
            return StatusCode(StatusCodes.Status201Created, resultado);
        }

        /// <summary>Autentica um usuário e retorna o token JWT.</summary>
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponseDTO), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var resultado = await _authService.LoginAsync(dto);
            if (resultado == null)
            {
                return Unauthorized(new ErroResponseDTO
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Mensagem = "E-mail ou senha inválidos."
                });
            }

            return Ok(resultado);
        }
    }
}