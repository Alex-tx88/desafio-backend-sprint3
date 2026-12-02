using SistemaProdutos.API.DTOs;
using SistemaProdutos.API.Models;
using SistemaProdutos.API.Repositories;

namespace SistemaProdutos.API.Services
{
    public class AuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly TokenService _tokenService;

        public AuthService(IUsuarioRepository usuarioRepository, TokenService tokenService)
        {
            _usuarioRepository = usuarioRepository;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDTO> RegistrarAsync(RegistroDTO dto)
        {
            if (await _usuarioRepository.EmailExisteAsync(dto.Email))
                throw new InvalidOperationException("Este e-mail já está cadastrado.");

            var usuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                Email = dto.Email.Trim().ToLower(),
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
                Role = "User" // Registro público sempre cria perfil User
            };

            await _usuarioRepository.AdicionarAsync(usuario);

            return new AuthResponseDTO
            {
                Token = _tokenService.GerarToken(usuario),
                Nome = usuario.Nome,
                Email = usuario.Email,
                Role = usuario.Role
            };
        }

        public async Task<AuthResponseDTO?> LoginAsync(LoginDTO dto)
        {
            var usuario = await _usuarioRepository.ObterPorEmailAsync(dto.Email.Trim().ToLower());
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
                return null;

            return new AuthResponseDTO
            {
                Token = _tokenService.GerarToken(usuario),
                Nome = usuario.Nome,
                Email = usuario.Email,
                Role = usuario.Role
            };
        }
    }
}