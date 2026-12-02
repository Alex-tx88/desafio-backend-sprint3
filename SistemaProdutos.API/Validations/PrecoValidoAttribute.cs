using System.ComponentModel.DataAnnotations;

namespace SistemaProdutos.API.Validations
{
    public class PrecoValidoAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is decimal preco && preco <= 0)
            {
                return new ValidationResult("O preço do produto deve ser maior que zero.");
            }
            return ValidationResult.Success;
        }
    }
}