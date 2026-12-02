using System.ComponentModel.DataAnnotations;

namespace SistemaProdutos.API.DTOs
{
    public class RegistroDTO
    {
        [Required(ErrorMessage = "O nome é obrigatório."), MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório."), EmailAddress(ErrorMessage = "E-mail inválido."), MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória."), MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres."), MaxLength(100)]
        public string Senha { get; set; } = string.Empty;
    }

    public class LoginDTO
    {
        [Required(ErrorMessage = "O e-mail é obrigatório."), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        public string Senha { get; set; } = string.Empty;
    }

    public class AuthResponseDTO
    {
        public string Token { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class ErroResponseDTO
    {
        public int Status { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public List<string>? Erros { get; set; }
    }
}