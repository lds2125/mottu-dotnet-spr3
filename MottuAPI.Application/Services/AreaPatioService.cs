using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MottuAPI.Application.DTOs.AreaPatio;
using MottuAPI.Application.Interfaces;

namespace MottuAPI.Application.Services
{
    public class AreaPatioService : IAreaPatioService
    {
        public async Task<IEnumerable<AreaPatioDto>> GetAllAreasPatioAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<AreaPatioDto> GetAreaPatioByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<AreaPatioDto>> GetAreasByPatioAsync(int idPatio)
        {
            throw new NotImplementedException();
        }

        public async Task<AreaPatioDto> CreateAreaPatioAsync(AreaPatioCreateDto areaPatioDto)
        {
            throw new NotImplementedException();
        }

        public async Task<AreaPatioDto> UpdateAreaPatioAsync(int id, AreaPatioUpdateDto areaPatioDto)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteAreaPatioAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
