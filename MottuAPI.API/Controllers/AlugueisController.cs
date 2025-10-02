using Microsoft.AspNetCore.Mvc;
using MottuAPI.API.DTOs;
using MottuAPI.API.Helpers;
using MottuAPI.Domain.Entities;
using MottuAPI.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MottuAPI.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AlugueisController : ControllerBase
    {
        private readonly IAluguelRepository _aluguelRepository;
        private readonly IMotoRepository _motoRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public AlugueisController(
            IAluguelRepository aluguelRepository,
            IMotoRepository motoRepository,
            IUsuarioRepository usuarioRepository)
        {
            _aluguelRepository = aluguelRepository;
            _motoRepository = motoRepository;
            _usuarioRepository = usuarioRepository;
        }

        /// <param name="page">Número da página (padrão: 1)</param>
        /// <param name="pageSize">Tamanho da página (padrão: 10, máximo: 100)</param>
        /// <returns>Lista paginada de aluguéis</returns>
        /// <response code="200">Retorna a lista de aluguéis</response>
        /// <response code="400">Parâmetros de paginação inválidos</response>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<AluguelDto>), 200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<PagedResult<AluguelDto>>> GetAlugueis(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1)
                return BadRequest("O número da página deve ser maior que zero.");

            if (pageSize < 1 || pageSize > 100)
                return BadRequest("O tamanho da página deve estar entre 1 e 100.");

            var totalCount = await _aluguelRepository.CountAsync();
            var alugueis = await _aluguelRepository.GetPagedAsync(page, pageSize);

            var alugueisDto = alugueis.Select(a => new AluguelDto
            {
                IdAluguel = a.IdAluguel,
                PlacaMoto = a.Moto?.PlacaMoto,
                NomeUsuario = a.Usuario?.NomeCompletoUsuario,
                DataInicioAluguel = a.DataInicioAluguel,
                DataFimAluguel = a.DataFimAluguel,
                DataDevolucaoReal = a.DataDevolucaoReal,
                ValorDiaria = a.ValorDiaria,
                ValorTotal = a.ValorTotal,
                ValorMulta = a.ValorMulta,
                StatusAluguel = a.StatusAluguel,
                ObservacoesAluguel = a.ObservacoesAluguel,
                DataCadastroAluguel = a.DataCadastroAluguel,
                DiasAluguel = (int)(a.DataFimAluguel - a.DataInicioAluguel).TotalDays,
                EmAtraso = a.DataDevolucaoReal.HasValue ? a.DataDevolucaoReal > a.DataFimAluguel : DateTime.Now > a.DataFimAluguel,
                Links = HateoasHelper.GenerateLinks(Request, "alugueis", a.IdAluguel)
            });

            var result = HateoasHelper.CreatePagedResult(alugueisDto, page, pageSize, totalCount, Request, "alugueis");
            return Ok(result);
        }

        /// <summary>
        /// Obtém um aluguel específico por ID
        /// </summary>
        /// <param name="id">ID do aluguel</param>
        /// <returns>Dados do aluguel</returns>
        /// <response code="200">Retorna os dados do aluguel</response>
        /// <response code="404">Aluguel não encontrado</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AluguelDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<AluguelDto>> GetAluguel(int id)
        {
            var aluguel = await _aluguelRepository.GetByIdAsync(id);
            if (aluguel == null)
                return NotFound($"Aluguel com ID {id} não encontrado.");

            var aluguelDto = new AluguelDto
            {
                IdAluguel = aluguel.IdAluguel,
                PlacaMoto = aluguel.Moto?.PlacaMoto,
                NomeUsuario = aluguel.Usuario?.NomeCompletoUsuario,
                DataInicioAluguel = aluguel.DataInicioAluguel,
                DataFimAluguel = aluguel.DataFimAluguel,
                DataDevolucaoReal = aluguel.DataDevolucaoReal,
                ValorDiaria = aluguel.ValorDiaria,
                ValorTotal = aluguel.ValorTotal,
                ValorMulta = aluguel.ValorMulta,
                StatusAluguel = aluguel.StatusAluguel,
                ObservacoesAluguel = aluguel.ObservacoesAluguel,
                DataCadastroAluguel = aluguel.DataCadastroAluguel,
                DiasAluguel = (int)(aluguel.DataFimAluguel - aluguel.DataInicioAluguel).TotalDays,
                EmAtraso = aluguel.DataDevolucaoReal.HasValue ? aluguel.DataDevolucaoReal > aluguel.DataFimAluguel : DateTime.Now > aluguel.DataFimAluguel,
                Links = HateoasHelper.GenerateLinks(Request, "alugueis", aluguel.IdAluguel)
            };

            return Ok(aluguelDto);
        }

        /// <summary>
        /// Obtém aluguéis por usuário
        /// </summary>
        /// <param name="usuarioId">ID do usuário</param>
        /// <returns>Lista de aluguéis do usuário</returns>
        /// <response code="200">Retorna a lista de aluguéis do usuário</response>
        /// <response code="404">Usuário não encontrado</response>
        [HttpGet("usuario/{usuarioId}")]
        [ProducesResponseType(typeof(IEnumerable<AluguelDto>), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<IEnumerable<AluguelDto>>> GetAluguelsByUsuario(int usuarioId)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(usuarioId);
            if (usuario == null)
                return NotFound($"Usuário com ID {usuarioId} não encontrado.");

            var alugueis = await _aluguelRepository.GetByUsuarioIdAsync(usuarioId);

            var alugueisDto = alugueis.Select(a => new AluguelDto
            {
                IdAluguel = a.IdAluguel,
                PlacaMoto = a.Moto?.PlacaMoto,
                NomeUsuario = a.Usuario?.NomeCompletoUsuario,
                DataInicioAluguel = a.DataInicioAluguel,
                DataFimAluguel = a.DataFimAluguel,
                DataDevolucaoReal = a.DataDevolucaoReal,
                ValorDiaria = a.ValorDiaria,
                ValorTotal = a.ValorTotal,
                ValorMulta = a.ValorMulta,
                StatusAluguel = a.StatusAluguel,
                ObservacoesAluguel = a.ObservacoesAluguel,
                DataCadastroAluguel = a.DataCadastroAluguel,
                DiasAluguel = (int)(a.DataFimAluguel - a.DataInicioAluguel).TotalDays,
                EmAtraso = a.DataDevolucaoReal.HasValue ? a.DataDevolucaoReal > a.DataFimAluguel : DateTime.Now > a.DataFimAluguel,
                Links = HateoasHelper.GenerateLinks(Request, "alugueis", a.IdAluguel)
            });

            return Ok(alugueisDto);
        }

        /// <summary>
        /// Obtém aluguéis ativos
        /// </summary>
        /// <returns>Lista de aluguéis ativos</returns>
        /// <response code="200">Retorna a lista de aluguéis ativos</response>
        [HttpGet("ativos")]
        [ProducesResponseType(typeof(IEnumerable<AluguelDto>), 200)]
        public async Task<ActionResult<IEnumerable<AluguelDto>>> GetAlugueisAtivos()
        {
            var alugueis = await _aluguelRepository.GetActiveRentalsAsync();

            var alugueisDto = alugueis.Select(a => new AluguelDto
            {
                IdAluguel = a.IdAluguel,
                PlacaMoto = a.Moto?.PlacaMoto,
                NomeUsuario = a.Usuario?.NomeCompletoUsuario,
                DataInicioAluguel = a.DataInicioAluguel,
                DataFimAluguel = a.DataFimAluguel,
                DataDevolucaoReal = a.DataDevolucaoReal,
                ValorDiaria = a.ValorDiaria,
                ValorTotal = a.ValorTotal,
                ValorMulta = a.ValorMulta,
                StatusAluguel = a.StatusAluguel,
                ObservacoesAluguel = a.ObservacoesAluguel,
                DataCadastroAluguel = a.DataCadastroAluguel,
                DiasAluguel = (int)(a.DataFimAluguel - a.DataInicioAluguel).TotalDays,
                EmAtraso = a.DataDevolucaoReal.HasValue ? a.DataDevolucaoReal > a.DataFimAluguel : DateTime.Now > a.DataFimAluguel,
                Links = HateoasHelper.GenerateLinks(Request, "alugueis", a.IdAluguel)
            });

            return Ok(alugueisDto);
        }

        /// <summary>
        /// Cria um novo aluguel
        /// </summary>
        /// <param name="createAluguelDto">Dados do aluguel a ser criado</param>
        /// <returns>Dados do aluguel criado</returns>
        /// <response code="201">Aluguel criado com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        /// <response code="404">Moto ou usuário não encontrado</response>
        /// <response code="409">Moto já está alugada</response>
        [HttpPost]
        [ProducesResponseType(typeof(AluguelDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<AluguelDto>> CreateAluguel([FromBody] CreateAluguelDto createAluguelDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verificar se a moto existe
            var moto = await _motoRepository.GetByIdAsync(createAluguelDto.IdMoto);
            if (moto == null)
                return NotFound($"Moto com ID {createAluguelDto.IdMoto} não encontrada.");

            // Verificar se o usuário existe
            var usuario = await _usuarioRepository.GetByIdAsync(createAluguelDto.IdUsuario);
            if (usuario == null)
                return NotFound($"Usuário com ID {createAluguelDto.IdUsuario} não encontrado.");

            // Verificar se a moto já está alugada
            var aluguelAtivo = await _aluguelRepository.GetActiveRentalByMotoIdAsync(createAluguelDto.IdMoto);
            if (aluguelAtivo != null)
                return Conflict($"A moto com placa {moto.PlacaMoto} já está alugada.");

            // Validar datas
            if (createAluguelDto.DataFimAluguel <= createAluguelDto.DataInicioAluguel)
                return BadRequest("A data de fim deve ser posterior à data de início.");

            var diasAluguel = (int)(createAluguelDto.DataFimAluguel - createAluguelDto.DataInicioAluguel).TotalDays;
            var valorTotal = diasAluguel * createAluguelDto.ValorDiaria;

            var aluguel = new Aluguel
            {
                IdMoto = createAluguelDto.IdMoto,
                IdUsuario = createAluguelDto.IdUsuario,
                DataInicioAluguel = createAluguelDto.DataInicioAluguel,
                DataFimAluguel = createAluguelDto.DataFimAluguel,
                ValorDiaria = createAluguelDto.ValorDiaria,
                ValorTotal = valorTotal,
                StatusAluguel = "ATIVO",
                ObservacoesAluguel = createAluguelDto.ObservacoesAluguel,
                DataCadastroAluguel = DateTime.UtcNow
            };

            var createdAluguel = await _aluguelRepository.AddAsync(aluguel);
            var aluguelCompleto = await _aluguelRepository.GetByIdAsync(createdAluguel.IdAluguel);

            var aluguelDto = new AluguelDto
            {
                IdAluguel = aluguelCompleto.IdAluguel,
                PlacaMoto = aluguelCompleto.Moto?.PlacaMoto,
                NomeUsuario = aluguelCompleto.Usuario?.NomeCompletoUsuario,
                DataInicioAluguel = aluguelCompleto.DataInicioAluguel,
                DataFimAluguel = aluguelCompleto.DataFimAluguel,
                DataDevolucaoReal = aluguelCompleto.DataDevolucaoReal,
                ValorDiaria = aluguelCompleto.ValorDiaria,
                ValorTotal = aluguelCompleto.ValorTotal,
                ValorMulta = aluguelCompleto.ValorMulta,
                StatusAluguel = aluguelCompleto.StatusAluguel,
                ObservacoesAluguel = aluguelCompleto.ObservacoesAluguel,
                DataCadastroAluguel = aluguelCompleto.DataCadastroAluguel,
                DiasAluguel = diasAluguel,
                EmAtraso = false,
                Links = HateoasHelper.GenerateLinks(Request, "alugueis", aluguelCompleto.IdAluguel)
            };

            return CreatedAtAction(nameof(GetAluguel), new { id = aluguelDto.IdAluguel }, aluguelDto);
        }

        /// <summary>
        /// Atualiza um aluguel existente
        /// </summary>
        /// <param name="id">ID do aluguel</param>
        /// <param name="updateAluguelDto">Dados a serem atualizados</param>
        /// <returns>Dados do aluguel atualizado</returns>
        /// <response code="200">Aluguel atualizado com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        /// <response code="404">Aluguel não encontrado</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(AluguelDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<AluguelDto>> UpdateAluguel(int id, [FromBody] UpdateAluguelDto updateAluguelDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var aluguel = await _aluguelRepository.GetByIdAsync(id);
            if (aluguel == null)
                return NotFound($"Aluguel com ID {id} não encontrado.");

            // Atualizar apenas os campos fornecidos
            if (updateAluguelDto.DataFimAluguel.HasValue)
            {
                if (updateAluguelDto.DataFimAluguel <= aluguel.DataInicioAluguel)
                    return BadRequest("A data de fim deve ser posterior à data de início.");
                
                aluguel.DataFimAluguel = updateAluguelDto.DataFimAluguel.Value;
                
                // Recalcular valor total
                var diasAluguel = (int)(aluguel.DataFimAluguel - aluguel.DataInicioAluguel).TotalDays;
                aluguel.ValorTotal = diasAluguel * aluguel.ValorDiaria;
            }

            if (updateAluguelDto.DataDevolucaoReal.HasValue)
                aluguel.DataDevolucaoReal = updateAluguelDto.DataDevolucaoReal;

            if (updateAluguelDto.ValorDiaria.HasValue)
            {
                aluguel.ValorDiaria = updateAluguelDto.ValorDiaria.Value;
                
                // Recalcular valor total
                var diasAluguel = (int)(aluguel.DataFimAluguel - aluguel.DataInicioAluguel).TotalDays;
                aluguel.ValorTotal = diasAluguel * aluguel.ValorDiaria;
            }

            if (updateAluguelDto.ValorTotal.HasValue)
                aluguel.ValorTotal = updateAluguelDto.ValorTotal;

            if (updateAluguelDto.ValorMulta.HasValue)
                aluguel.ValorMulta = updateAluguelDto.ValorMulta;

            if (!string.IsNullOrEmpty(updateAluguelDto.StatusAluguel))
                aluguel.StatusAluguel = updateAluguelDto.StatusAluguel;

            if (!string.IsNullOrEmpty(updateAluguelDto.ObservacoesAluguel))
                aluguel.ObservacoesAluguel = updateAluguelDto.ObservacoesAluguel;

            aluguel.DataUltimaAtualizacaoAluguel = DateTime.UtcNow;

            await _aluguelRepository.UpdateAsync(aluguel);
            var aluguelAtualizado = await _aluguelRepository.GetByIdAsync(id);

            var aluguelDto = new AluguelDto
            {
                IdAluguel = aluguelAtualizado.IdAluguel,
                PlacaMoto = aluguelAtualizado.Moto?.PlacaMoto,
                NomeUsuario = aluguelAtualizado.Usuario?.NomeCompletoUsuario,
                DataInicioAluguel = aluguelAtualizado.DataInicioAluguel,
                DataFimAluguel = aluguelAtualizado.DataFimAluguel,
                DataDevolucaoReal = aluguelAtualizado.DataDevolucaoReal,
                ValorDiaria = aluguelAtualizado.ValorDiaria,
                ValorTotal = aluguelAtualizado.ValorTotal,
                ValorMulta = aluguelAtualizado.ValorMulta,
                StatusAluguel = aluguelAtualizado.StatusAluguel,
                ObservacoesAluguel = aluguelAtualizado.ObservacoesAluguel,
                DataCadastroAluguel = aluguelAtualizado.DataCadastroAluguel,
                DiasAluguel = (int)(aluguelAtualizado.DataFimAluguel - aluguelAtualizado.DataInicioAluguel).TotalDays,
                EmAtraso = aluguelAtualizado.DataDevolucaoReal.HasValue ? aluguelAtualizado.DataDevolucaoReal > aluguelAtualizado.DataFimAluguel : DateTime.Now > aluguelAtualizado.DataFimAluguel,
                Links = HateoasHelper.GenerateLinks(Request, "alugueis", aluguelAtualizado.IdAluguel)
            };

            return Ok(aluguelDto);
        }

        /// <summary>
        /// Finaliza um aluguel
        /// </summary>
        /// <param name="id">ID do aluguel</param>
        /// <param name="finalizarAluguelDto">Dados para finalização</param>
        /// <returns>Dados do aluguel finalizado</returns>
        /// <response code="200">Aluguel finalizado com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        /// <response code="404">Aluguel não encontrado</response>
        [HttpPost("{id}/finalizar")]
        [ProducesResponseType(typeof(AluguelDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<AluguelDto>> FinalizarAluguel(int id, [FromBody] FinalizarAluguelDto finalizarAluguelDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var aluguel = await _aluguelRepository.GetByIdAsync(id);
            if (aluguel == null)
                return NotFound($"Aluguel com ID {id} não encontrado.");

            if (aluguel.StatusAluguel == "FINALIZADO")
                return BadRequest("Este aluguel já foi finalizado.");

            aluguel.DataDevolucaoReal = finalizarAluguelDto.DataDevolucaoReal;
            aluguel.StatusAluguel = "FINALIZADO";

            // Calcular multa se houver atraso
            if (finalizarAluguelDto.DataDevolucaoReal > aluguel.DataFimAluguel)
            {
                var diasAtraso = (int)(finalizarAluguelDto.DataDevolucaoReal - aluguel.DataFimAluguel).TotalDays;
                aluguel.ValorMulta = diasAtraso * aluguel.ValorDiaria * 0.5m; // 50% da diária por dia de atraso
            }

            if (!string.IsNullOrEmpty(finalizarAluguelDto.ObservacoesAluguel))
                aluguel.ObservacoesAluguel = finalizarAluguelDto.ObservacoesAluguel;

            aluguel.DataUltimaAtualizacaoAluguel = DateTime.UtcNow;

            await _aluguelRepository.UpdateAsync(aluguel);
            var aluguelFinalizado = await _aluguelRepository.GetByIdAsync(id);

            var aluguelDto = new AluguelDto
            {
                IdAluguel = aluguelFinalizado.IdAluguel,
                PlacaMoto = aluguelFinalizado.Moto?.PlacaMoto,
                NomeUsuario = aluguelFinalizado.Usuario?.NomeCompletoUsuario,
                DataInicioAluguel = aluguelFinalizado.DataInicioAluguel,
                DataFimAluguel = aluguelFinalizado.DataFimAluguel,
                DataDevolucaoReal = aluguelFinalizado.DataDevolucaoReal,
                ValorDiaria = aluguelFinalizado.ValorDiaria,
                ValorTotal = aluguelFinalizado.ValorTotal,
                ValorMulta = aluguelFinalizado.ValorMulta,
                StatusAluguel = aluguelFinalizado.StatusAluguel,
                ObservacoesAluguel = aluguelFinalizado.ObservacoesAluguel,
                DataCadastroAluguel = aluguelFinalizado.DataCadastroAluguel,
                DiasAluguel = (int)(aluguelFinalizado.DataFimAluguel - aluguelFinalizado.DataInicioAluguel).TotalDays,
                EmAtraso = aluguelFinalizado.DataDevolucaoReal > aluguelFinalizado.DataFimAluguel,
                Links = HateoasHelper.GenerateLinks(Request, "alugueis", aluguelFinalizado.IdAluguel)
            };

            return Ok(aluguelDto);
        }

        /// <summary>
        /// Remove um aluguel
        /// </summary>
        /// <param name="id">ID do aluguel</param>
        /// <returns>Confirmação da remoção</returns>
        /// <response code="204">Aluguel removido com sucesso</response>
        /// <response code="404">Aluguel não encontrado</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteAluguel(int id)
        {
            var aluguel = await _aluguelRepository.GetByIdAsync(id);
            if (aluguel == null)
                return NotFound($"Aluguel com ID {id} não encontrado.");

            await _aluguelRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}

