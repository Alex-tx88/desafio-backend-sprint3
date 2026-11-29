using System.ComponentModel.DataAnnotations;

namespace SistemaProdutos.API.DTOs;

public record ProdutoCreateDTO(
    [Required(ErrorMessage = "O nome é obrigatório.")] string Nome,
    string Descricao,
    [Range(0.01, 999999.99, ErrorMessage = "O preço deve ser maior que zero.")] decimal Preco,
    [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo.")] int Estoque
);

public record ProdutoUpdateDTO(
    [Required] string Nome,
    string Descricao,
    [Range(0.01, 999999.99)] decimal Preco,
    [Range(0, int.MaxValue)] int Estoque
);

public record ProdutoResponseDTO(int Id, string Nome, string Descricao, decimal Preco, int Estoque);