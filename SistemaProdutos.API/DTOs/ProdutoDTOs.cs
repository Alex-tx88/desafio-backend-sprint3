using System.ComponentModel.DataAnnotations;
using SistemaProdutos.API.Validations;

namespace SistemaProdutos.API.DTOs
{
    public class ProdutoCreateDTO
    {
        [Required(ErrorMessage = "O nome do produto é obrigatório."), MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descricao { get; set; }

        [Required(ErrorMessage = "O preço é obrigatório."), PrecoValido]
        public decimal Preco { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo.")]
        public int Estoque { get; set; }
    }

    public class ProdutoUpdateDTO : ProdutoCreateDTO { }

    public record ProdutoResponseDTO(int Id, string Nome, string? Descricao, decimal Preco, int Estoque);
}