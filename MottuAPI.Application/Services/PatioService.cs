using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MottuAPI.Application.DTOs.Patio;
using MottuAPI.Application.Interfaces;

namespace MottuAPI.Application.Services
{
    public class PatioService : IPatioService
    {
        public async Task<IEnumerable<PatioDto>> GetAllPatiosAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<PatioDto> GetPatioByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<PatioDto>> GetPatiosByFilialAsync(int idFilial)
        {
            throw new NotImplementedException();
        }

        public async Task<PatioDto> CreatePatioAsync(PatioCreateDto patioDto)
        {
            throw new NotImplementedException();
        }

        public async Task<PatioDto> UpdatePatioAsync(int id, PatioUpdateDto patioDto)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeletePatioAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
