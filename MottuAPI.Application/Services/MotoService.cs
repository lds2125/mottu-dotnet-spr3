using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MottuAPI.Application.DTOs.Moto;
using MottuAPI.Application.Interfaces;

namespace MottuAPI.Application.Services
{
    public class MotoService : IMotoService
    {
        public async Task<IEnumerable<MotoDto>> GetAllMotosAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<MotoDto> GetMotoByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<MotoDto>> GetMotosByFilialAsync(int idFilial)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<MotoDto>> GetMotosByStatusAsync(int idStatus)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<MotoDto>> GetMotosByPatioAsync(int idPatio)
        {
            throw new NotImplementedException();
        }

        public async Task<MotoDto> CreateMotoAsync(MotoCreateDto motoDto)
        {
            throw new NotImplementedException();
        }

        public async Task<MotoDto> UpdateMotoAsync(int id, MotoUpdateDto motoDto)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteMotoAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
