using Microsoft.EntityFrameworkCore;
using MottuAPI.Domain.Entities;
using MottuAPI.Infrastructure.Data;
using MottuAPI.Infrastructure.Repositories.Interfaces;
using System.Threading.Tasks;

namespace MottuAPI.Infrastructure.Repositories
{
    public class MotoRepository : GenericRepository<Moto>, IMotoRepository
    {
        private readonly ApplicationDbContext _ctx;

        public MotoRepository(ApplicationDbContext context) : base(context)
        {
            _ctx = context;
        }

        public async Task<Moto> GetByPlacaAsync(string placa)
        {
            return await _dbSet
                .Include(m => m.TipoMoto)
                .Include(m => m.StatusMotoAtual)
                .Include(m => m.FilialBase)
                .FirstOrDefaultAsync(m => m.PlacaMoto == placa);
        }

        public async Task<bool> ExistsByPlacaAsync(string placa)
        {
         
            return await _dbSet.AnyAsync(m => m.PlacaMoto == placa);
        }

        public override async Task<Moto> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(m => m.TipoMoto)
                .Include(m => m.StatusMotoAtual)
                .Include(m => m.FilialBase)
                .FirstOrDefaultAsync(m => m.IdMoto == id);
        }
    }
}
  