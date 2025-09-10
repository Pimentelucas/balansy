using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AluguelEquipamentosApi.Models;
using AluguelEquipamentosApi.Data;
using AluguelEquipamentosApi.DTOs.Requests;
using AluguelEquipamentosApi.DTOs.Responses;
using AluguelEquipamentosApi.Helpers;

namespace AluguelEquipamentosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EquipamentosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtHelper _jwtHelper;

        public EquipamentosController(AppDbContext context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        [HttpGet]
        public async Task<IActionResult> GetEquipamentos([FromQuery] string? categoria, [FromQuery] string? localizacao, [FromQuery] decimal? precoMin, [FromQuery] decimal? precoMax)
        {
            var query = _context.Equipamentos.AsQueryable();

            if (!string.IsNullOrEmpty(categoria))
                query = query.Where(e => e.Categoria.Contains(categoria));

            if (!string.IsNullOrEmpty(localizacao))
                query = query.Where(e => e.Localizacao.Contains(localizacao));

            if (precoMin.HasValue)
                query = query.Where(e => e.PrecoPorPeriodo >= precoMin.Value);

            if (precoMax.HasValue)
                query = query.Where(e => e.PrecoPorPeriodo <= precoMax.Value);

            var equipamentos = await query.Include(e => e.Proprietario).ToListAsync();
            var response = equipamentos.Select(e => new EquipamentoResponse
            {
                Id = e.Id,
                Titulo = e.Titulo,
                Descricao = e.Descricao,
                PrecoPorPeriodo = e.PrecoPorPeriodo,
                Periodo = e.Periodo,
                Categoria = e.Categoria,
                Localizacao = e.Localizacao,
                Fotos = e.Fotos,
                ProprietarioNome = e.Proprietario.Nome
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEquipamento(int id)
        {
            var equipamento = await _context.Equipamentos
                .Include(e => e.Proprietario)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipamento == null)
                return NotFound();

            var response = new EquipamentoResponse
            {
                Id = equipamento.Id,
                Titulo = equipamento.Titulo,
                Descricao = equipamento.Descricao,
                PrecoPorPeriodo = equipamento.PrecoPorPeriodo,
                Periodo = equipamento.Periodo,
                Categoria = equipamento.Categoria,
                Localizacao = equipamento.Localizacao,
                Fotos = equipamento.Fotos,
                ProprietarioNome = equipamento.Proprietario.Nome
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEquipamento([FromBody] CreateEquipamentoRequest request)
        {
            var userId = _jwtHelper.GetUserIdFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
            if (userId == 0)
                return Unauthorized();

            var equipamento = new Equipamento
            {
                Titulo = request.Titulo,
                Descricao = request.Descricao,
                PrecoPorPeriodo = request.PrecoPorPeriodo,
                Periodo = request.Periodo,
                Categoria = request.Categoria,
                Localizacao = request.Localizacao,
                Fotos = request.Fotos,
                ProprietarioId = userId
            };

            _context.Equipamentos.Add(equipamento);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEquipamento), new { id = equipamento.Id }, equipamento);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEquipamento(int id, [FromBody] UpdateEquipamentoRequest request)
        {
            var userId = _jwtHelper.GetUserIdFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
            if (userId == 0)
                return Unauthorized();

            var equipamento = await _context.Equipamentos.FindAsync(id);
            if (equipamento == null)
                return NotFound();

            if (equipamento.ProprietarioId != userId)
                return Forbid();

            equipamento.Titulo = request.Titulo ?? equipamento.Titulo;
            equipamento.Descricao = request.Descricao ?? equipamento.Descricao;
            equipamento.PrecoPorPeriodo = request.PrecoPorPeriodo ?? equipamento.PrecoPorPeriodo;
            equipamento.Periodo = request.Periodo ?? equipamento.Periodo;
            equipamento.Categoria = request.Categoria ?? equipamento.Categoria;
            equipamento.Localizacao = request.Localizacao ?? equipamento.Localizacao;
            equipamento.Fotos = request.Fotos ?? equipamento.Fotos;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEquipamento(int id)
        {
            var userId = _jwtHelper.GetUserIdFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
            if (userId == 0)
                return Unauthorized();

            var equipamento = await _context.Equipamentos.FindAsync(id);
            if (equipamento == null)
                return NotFound();

            if (equipamento.ProprietarioId != userId)
                return Forbid();

            _context.Equipamentos.Remove(equipamento);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
