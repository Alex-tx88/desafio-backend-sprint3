using System.ComponentModel.DataAnnotations;

namespace SistemaProdutos.API.DTOs;

public record RegistroUsuarioDTO(
    [Required] string Nome,
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Senha,
    string Role = "User"
);

public record LoginDTO(
    [Required, EmailAddress] string Email,
    [Required] string Senha
);

public record AuthResponseDTO(string Token, string Nome, string Role);