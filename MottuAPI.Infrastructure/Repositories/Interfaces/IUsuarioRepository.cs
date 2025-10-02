using MottuAPI.Domain.Entities;
using System.Threading.Tasks;

namespace MottuAPI.Infrastructure.Repositories.Interfaces
{
    public interface IUsuarioRepository : IGenericRepository<Usuario>
    {
        Task<Usuario> GetByLoginAsync(string login);
        Task<Usuario> GetByEmailAsync(string email);
        Task<bool> ExistsByLoginAsync(string login);
        Task<bool> ExistsByEmailAsync(string email);
    }
}

