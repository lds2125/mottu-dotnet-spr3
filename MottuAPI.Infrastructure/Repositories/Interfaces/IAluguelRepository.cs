using MottuAPI.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MottuAPI.Infrastructure.Repositories.Interfaces
{
    public interface IAluguelRepository : IGenericRepository<Aluguel>
    {
        Task<IEnumerable<Aluguel>> GetByUsuarioIdAsync(int usuarioId);
        Task<IEnumerable<Aluguel>> GetByMotoIdAsync(int motoId);
        Task<IEnumerable<Aluguel>> GetActiveRentalsAsync();
        Task<Aluguel> GetActiveRentalByMotoIdAsync(int motoId);
    }
}

