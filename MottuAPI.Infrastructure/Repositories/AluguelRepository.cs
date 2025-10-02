using Microsoft.EntityFrameworkCore;
using MottuAPI.Domain.Entities;
using MottuAPI.Infrastructure.Data;
using MottuAPI.Infrastructure.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MottuAPI.Infrastructure.Repositories
{
    public class AluguelRepository : GenericRepository<Aluguel>, IAluguelRepository
    {
        public AluguelRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Aluguel>> GetByUsuarioIdAsync(int usuarioId)
        {
            return await _dbSet
                .Include(a => a.Moto)
                .Include(a => a.Usuario)
                .Where(a => a.IdUsuario == usuarioId)
                .OrderByDescending(a => a.DataCadastroAluguel)
                .ToListAsync();
        }

        public async Task<IEnumerable<Aluguel>> GetByMotoIdAsync(int motoId)
        {
            return await _dbSet
                .Include(a => a.Moto)
                .Include(a => a.Usuario)
                .Where(a => a.IdMoto == motoId)
                .OrderByDescending(a => a.DataCadastroAluguel)
                .ToListAsync();
        }

        public async Task<IEnumerable<Aluguel>> GetActiveRentalsAsync()
        {
            return await _dbSet
                .Include(a => a.Moto)
                .Include(a => a.Usuario)
                .Where(a => a.StatusAluguel == "ATIVO")
                .ToListAsync();
        }

        public async Task<Aluguel> GetActiveRentalByMotoIdAsync(int motoId)
        {
            return await _dbSet
                .Include(a => a.Moto)
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.IdMoto == motoId && a.StatusAluguel == "ATIVO");
        }

        public override async Task<Aluguel> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(a => a.Moto)
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.IdAluguel == id);
        }
    }
}

