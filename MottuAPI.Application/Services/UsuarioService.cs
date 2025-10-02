using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MottuAPI.Application.DTOs.Usuario;
using MottuAPI.Application.Interfaces;

namespace MottuAPI.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        public async Task<IEnumerable<UsuarioDto>> GetAllUsuariosAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<UsuarioDto> GetUsuarioByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<UsuarioDto> GetUsuarioByLoginAsync(string login)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<UsuarioDto>> GetUsuariosByTipoAsync(int idTipoUsuario)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<UsuarioDto>> GetUsuariosByFilialAsync(int idFilial)
        {
            throw new NotImplementedException();
        }

        public async Task<UsuarioDto> CreateUsuarioAsync(UsuarioCreateDto usuarioDto)
        {
            throw new NotImplementedException();
        }

        public async Task<UsuarioDto> UpdateUsuarioAsync(int id, UsuarioUpdateDto usuarioDto)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateUsuarioSenhaAsync(int id, UsuarioSenhaUpdateDto senhaDto)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteUsuarioAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
