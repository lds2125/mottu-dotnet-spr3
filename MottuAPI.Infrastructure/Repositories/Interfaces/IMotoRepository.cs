using MottuAPI.Domain.Entities;
using System.Threading.Tasks;

namespace MottuAPI.Infrastructure.Repositories.Interfaces
{
    public interface IMotoRepository : IGenericRepository<Moto>
    {
        Task<Moto> GetByPlacaAsync(string placa);
        Task<bool> ExistsByPlacaAsync(string placa);
    }
}

