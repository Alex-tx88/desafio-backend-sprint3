using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaProdutos.API.Models;

public class Produto
{
    public int Id { get; set; }
    [Required] public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    [Column(TypeName = "decimal(10,2)")]
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}