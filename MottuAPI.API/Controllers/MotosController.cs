using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MottuAPI.API.DTOs;
using MottuAPI.API.Helpers;
using MottuAPI.Domain.Entities;
using MottuAPI.Infrastructure.Data;
using MottuAPI.Infrastructure.Repositories.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MottuAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class MotosController : ControllerBase
    {
        private readonly IMotoRepository _motoRepository;
        private readonly ApplicationDbContext _ctx;

        public MotosController(IMotoRepository motoRepository, ApplicationDbContext ctx)
        {
            _motoRepository = motoRepository;
            _ctx = ctx;
        }

        // GET paginado
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<MotoDto>), 200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<PagedResult<MotoDto>>> GetMotos(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1) return BadRequest("O número da página deve ser maior que zero.");
            if (pageSize < 1 || pageSize > 100) return BadRequest("O tamanho da página deve estar entre 1 e 100.");

            var totalCount = await _motoRepository.CountAsync();
            var motos = await _motoRepository.GetPagedAsync(page, pageSize);

            var motosDto = motos.Select(m => new MotoDto
            {
                IdMoto = m.IdMoto,
                PlacaMoto = m.PlacaMoto,
                ChassiMoto = m.ChassiMoto,
                RenavamMoto = m.RenavamMoto,
                AnoFabricacaoMoto = m.AnoFabricacaoMoto,
                AnoModeloMoto = m.AnoModeloMoto,
                CorMoto = m.CorMoto,
                TipoMoto = m.TipoMoto?.ModeloMoto,
                StatusAtual = m.StatusMotoAtual?.DescricaoStatus,
                FilialBase = m.FilialBase?.NomeFilial,
                UltimaLocalizacaoLatitude = m.UltimaLocalizacaoLatitude,
                UltimaLocalizacaoLongitude = m.UltimaLocalizacaoLongitude,
                TimestampUltimaLocalizacao = m.TimestampUltimaLocalizacao,
                ObservacoesMoto = m.ObservacoesMoto,
                DataCadastroMoto = m.DataCadastroMoto,
                Links = HateoasHelper.GenerateLinks(Request, "motos", m.IdMoto)
            });

            var result = HateoasHelper.CreatePagedResult(motosDto, page, pageSize, totalCount, Request, "motos");
            return Ok(result);
        }

        // GET por ID
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MotoDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<MotoDto>> GetMoto(int id)
        {
            var moto = await _motoRepository.GetByIdAsync(id);
            if (moto == null) return NotFound($"Moto com ID {id} não encontrada.");

            var motoDto = new MotoDto
            {
                IdMoto = moto.IdMoto,
                PlacaMoto = moto.PlacaMoto,
                ChassiMoto = moto.ChassiMoto,
                RenavamMoto = moto.RenavamMoto,
                AnoFabricacaoMoto = moto.AnoFabricacaoMoto,
                AnoModeloMoto = moto.AnoModeloMoto,
                CorMoto = moto.CorMoto,
                TipoMoto = moto.TipoMoto?.ModeloMoto,
                StatusAtual = moto.StatusMotoAtual?.DescricaoStatus,
                FilialBase = moto.FilialBase?.NomeFilial,
                UltimaLocalizacaoLatitude = moto.UltimaLocalizacaoLatitude,
                UltimaLocalizacaoLongitude = moto.UltimaLocalizacaoLongitude,
                TimestampUltimaLocalizacao = moto.TimestampUltimaLocalizacao,
                ObservacoesMoto = moto.ObservacoesMoto,
                DataCadastroMoto = moto.DataCadastroMoto,
                Links = HateoasHelper.GenerateLinks(Request, "motos", moto.IdMoto)
            };

            return Ok(motoDto);
        }

        // GET por placa
        [HttpGet("placa/{placa}")]
        [ProducesResponseType(typeof(MotoDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<MotoDto>> GetMotoByPlaca(string placa)
        {
            var moto = await _motoRepository.GetByPlacaAsync(placa);
            if (moto == null) return NotFound($"Moto com placa {placa} não encontrada.");

            var motoDto = new MotoDto
            {
                IdMoto = moto.IdMoto,
                PlacaMoto = moto.PlacaMoto,
                ChassiMoto = moto.ChassiMoto,
                RenavamMoto = moto.RenavamMoto,
                AnoFabricacaoMoto = moto.AnoFabricacaoMoto,
                AnoModeloMoto = moto.AnoModeloMoto,
                CorMoto = moto.CorMoto,
                TipoMoto = moto.TipoMoto?.ModeloMoto,
                StatusAtual = moto.StatusMotoAtual?.DescricaoStatus,
                FilialBase = moto.FilialBase?.NomeFilial,
                UltimaLocalizacaoLatitude = moto.UltimaLocalizacaoLatitude,
                UltimaLocalizacaoLongitude = moto.UltimaLocalizacaoLongitude,
                TimestampUltimaLocalizacao = moto.TimestampUltimaLocalizacao,
                ObservacoesMoto = moto.ObservacoesMoto,
                DataCadastroMoto = moto.DataCadastroMoto,
                Links = HateoasHelper.GenerateLinks(Request, "motos", moto.IdMoto)
            };

            return Ok(motoDto);
        }

        // POST
        [HttpPost]
        [ProducesResponseType(typeof(MotoDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<MotoDto>> CreateMoto([FromBody] CreateMotoDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Normaliza placa
            dto.PlacaMoto = dto.PlacaMoto?.Trim().ToUpperInvariant();

            // Placa duplicada
            if (await _motoRepository.ExistsByPlacaAsync(dto.PlacaMoto))
                return Conflict($"Já existe uma moto com a placa {dto.PlacaMoto}.");

            try
            {
                var moto = new Moto
                {
                    PlacaMoto = dto.PlacaMoto,
                    IdTipoMoto = dto.IdTipoMoto,
                    ChassiMoto = dto.ChassiMoto,
                    RenavamMoto = dto.RenavamMoto,
                    AnoFabricacaoMoto = dto.AnoFabricacaoMoto,
                    AnoModeloMoto = dto.AnoModeloMoto,
                    CorMoto = dto.CorMoto,
                    IdFilialBase = dto.IdFilialBase,
                    IdStatusMotoAtual = dto.IdStatusMotoAtual,
                    ObservacoesMoto = dto.ObservacoesMoto,
                    DataCadastroMoto = DateTime.UtcNow
                };

                var created = await _motoRepository.AddAsync(moto);
                var full = await _motoRepository.GetByIdAsync(created.IdMoto);

                var motoDto = new MotoDto
                {
                    IdMoto = full.IdMoto,
                    PlacaMoto = full.PlacaMoto,
                    ChassiMoto = full.ChassiMoto,
                    RenavamMoto = full.RenavamMoto,
                    AnoFabricacaoMoto = full.AnoFabricacaoMoto,
                    AnoModeloMoto = full.AnoModeloMoto,
                    CorMoto = full.CorMoto,
                    TipoMoto = full.TipoMoto?.ModeloMoto,
                    StatusAtual = full.StatusMotoAtual?.DescricaoStatus,
                    FilialBase = full.FilialBase?.NomeFilial,
                    UltimaLocalizacaoLatitude = full.UltimaLocalizacaoLatitude,
                    UltimaLocalizacaoLongitude = full.UltimaLocalizacaoLongitude,
                    TimestampUltimaLocalizacao = full.TimestampUltimaLocalizacao,
                    ObservacoesMoto = full.ObservacoesMoto,
                    DataCadastroMoto = full.DataCadastroMoto,
                    Links = HateoasHelper.GenerateLinks(Request, "motos", full.IdMoto)
                };

                return CreatedAtAction(nameof(GetMoto), new { id = motoDto.IdMoto }, motoDto);
            }
            catch (DbUpdateException ex)
            {
                // Mostra a causa real (FK/constraint) para o app
                return Problem(
                    title: "Erro ao salvar moto",
                    detail: ex.InnerException?.Message ?? ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        // PUT
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(MotoDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<MotoDto>> UpdateMoto(int id, [FromBody] UpdateMotoDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var moto = await _motoRepository.GetByIdAsync(id);
            if (moto == null) return NotFound($"Moto com ID {id} não encontrada.");

            if (!string.IsNullOrWhiteSpace(dto.PlacaMoto))
            {
                var novaPlaca = dto.PlacaMoto.Trim().ToUpperInvariant();
                if (novaPlaca != moto.PlacaMoto && await _motoRepository.ExistsByPlacaAsync(novaPlaca))
                    return Conflict($"Já existe uma moto com a placa {novaPlaca}.");
                moto.PlacaMoto = novaPlaca;
            }

            if (dto.IdTipoMoto.HasValue) moto.IdTipoMoto = dto.IdTipoMoto.Value;
            if (!string.IsNullOrEmpty(dto.ChassiMoto)) moto.ChassiMoto = dto.ChassiMoto;
            if (!string.IsNullOrEmpty(dto.RenavamMoto)) moto.RenavamMoto = dto.RenavamMoto;
            if (dto.AnoFabricacaoMoto.HasValue) moto.AnoFabricacaoMoto = dto.AnoFabricacaoMoto;
            if (dto.AnoModeloMoto.HasValue) moto.AnoModeloMoto = dto.AnoModeloMoto;
            if (!string.IsNullOrEmpty(dto.CorMoto)) moto.CorMoto = dto.CorMoto;
            if (dto.IdFilialBase.HasValue) moto.IdFilialBase = dto.IdFilialBase;
            if (dto.IdStatusMotoAtual.HasValue) moto.IdStatusMotoAtual = dto.IdStatusMotoAtual.Value;
            if (dto.IdVagaAtual.HasValue) moto.IdVagaAtual = dto.IdVagaAtual;
            if (!string.IsNullOrEmpty(dto.ObservacoesMoto)) moto.ObservacoesMoto = dto.ObservacoesMoto;

            moto.DataUltimaAtualizacaoMoto = DateTime.UtcNow;

            await _motoRepository.UpdateAsync(moto);
            var full = await _motoRepository.GetByIdAsync(id);

            var motoDto = new MotoDto
            {
                IdMoto = full.IdMoto,
                PlacaMoto = full.PlacaMoto,
                ChassiMoto = full.ChassiMoto,
                RenavamMoto = full.RenavamMoto,
                AnoFabricacaoMoto = full.AnoFabricacaoMoto,
                AnoModeloMoto = full.AnoModeloMoto,
                CorMoto = full.CorMoto,
                TipoMoto = full.TipoMoto?.ModeloMoto,
                StatusAtual = full.StatusMotoAtual?.DescricaoStatus,
                FilialBase = full.FilialBase?.NomeFilial,
                UltimaLocalizacaoLatitude = full.UltimaLocalizacaoLatitude,
                UltimaLocalizacaoLongitude = full.UltimaLocalizacaoLongitude,
                TimestampUltimaLocalizacao = full.TimestampUltimaLocalizacao,
                ObservacoesMoto = full.ObservacoesMoto,
                DataCadastroMoto = full.DataCadastroMoto,
                Links = HateoasHelper.GenerateLinks(Request, "motos", full.IdMoto)
            };

            return Ok(motoDto);
        }

        // DELETE
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteMoto(int id)
        {
            var moto = await _motoRepository.GetByIdAsync(id);
            if (moto == null) return NotFound($"Moto com ID {id} não encontrada.");

            await _motoRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
