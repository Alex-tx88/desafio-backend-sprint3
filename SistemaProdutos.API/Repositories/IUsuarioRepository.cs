using SistemaProdutos.API.Models;

namespace SistemaProdutos.API.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObterPorEmailAsync(string email);
        Task<bool> EmailExisteAsync(string email);
        Task AdicionarAsync(Usuario usuario);
    }
}