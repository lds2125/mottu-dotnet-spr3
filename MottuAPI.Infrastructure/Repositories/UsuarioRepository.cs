using Microsoft.EntityFrameworkCore;
using MottuAPI.Domain.Entities;
using MottuAPI.Infrastructure.Data;
using MottuAPI.Infrastructure.Repositories.Interfaces;
using System.Threading.Tasks;

namespace MottuAPI.Infrastructure.Repositories
{
    public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Usuario> GetByLoginAsync(string login)
        {
            return await _dbSet
                .Include(u => u.TipoUsuario)
                .Include(u => u.FilialAssociada)
                .FirstOrDefaultAsync(u => u.LoginUsuario == login);
        }

        public async Task<Usuario> GetByEmailAsync(string email)
        {
            return await _dbSet
                .Include(u => u.TipoUsuario)
                .Include(u => u.FilialAssociada)
                .FirstOrDefaultAsync(u => u.EmailUsuario == email);
        }

        public async Task<bool> ExistsByLoginAsync(string login)
        {
            return await _dbSet.AnyAsync(u => u.LoginUsuario == login);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.EmailUsuario == email);
        }

        public override async Task<Usuario> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(u => u.TipoUsuario)
                .Include(u => u.FilialAssociada)
                .FirstOrDefaultAsync(u => u.IdUsuario == id);
        }
    }
}

