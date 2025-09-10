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
    public class AlugueisController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtHelper _jwtHelper;

        public AlugueisController(AppDbContext context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAlugueis()
        {
            var userId = _jwtHelper.GetUserIdFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
            if (userId == 0)
                return Unauthorized();

            var alugueis = await _context.Alugueis
                .Include(a => a.Equipamento)
                .Include(a => a.Locatario)
                .Where(a => a.LocatarioId == userId || a.Equipamento.ProprietarioId == userId)
                .ToListAsync();

            var response = alugueis.Select(a => new AluguelResponse
            {
                Id = a.Id,
                EquipamentoTitulo = a.Equipamento.Titulo,
                LocatarioNome = a.Locatario.Nome,
                DataInicio = a.DataInicio,
                DataFim = a.DataFim,
                ValorTotal = a.ValorTotal,
                Status = a.Status
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAluguel(int id)
        {
            var userId = _jwtHelper.GetUserIdFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
            if (userId == 0)
                return Unauthorized();

            var aluguel = await _context.Alugueis
                .Include(a => a.Equipamento)
                .Include(a => a.Locatario)
                .FirstOrDefaultAsync(a => a.Id == id && (a.LocatarioId == userId || a.Equipamento.ProprietarioId == userId));

            if (aluguel == null)
                return NotFound();

            var response = new AluguelResponse
            {
                Id = aluguel.Id,
                EquipamentoTitulo = aluguel.Equipamento.Titulo,
                LocatarioNome = aluguel.Locatario.Nome,
                DataInicio = aluguel.DataInicio,
                DataFim = aluguel.DataFim,
                ValorTotal = aluguel.ValorTotal,
                Status = aluguel.Status
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAluguel([FromBody] CreateAluguelRequest request)
        {
            var userId = _jwtHelper.GetUserIdFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
            if (userId == 0)
                return Unauthorized();

            var equipamento = await _context.Equipamentos.FindAsync(request.EquipamentoId);
            if (equipamento == null)
                return NotFound("Equipamento não encontrado");

            if (equipamento.ProprietarioId == userId)
                return BadRequest("Não é possível alugar seu próprio equipamento");

            // Verificar disponibilidade (simplificado - em produção, verificar calendário)
            var conflito = await _context.Alugueis
                .AnyAsync(a => a.EquipamentoId == request.EquipamentoId &&
                              a.Status != "Cancelado" &&
                              ((request.DataInicio >= a.DataInicio && request.DataInicio <= a.DataFim) ||
                               (request.DataFim >= a.DataInicio && request.DataFim <= a.DataFim) ||
                               (request.DataInicio <= a.DataInicio && request.DataFim >= a.DataFim)));

            if (conflito)
                return BadRequest("Equipamento não disponível nas datas solicitadas");

            var dias = (request.DataFim - request.DataInicio).Days;
            var valorTotal = equipamento.PrecoPorPeriodo * dias;

            var aluguel = new Aluguel
            {
                EquipamentoId = request.EquipamentoId,
                LocatarioId = userId,
                DataInicio = request.DataInicio,
                DataFim = request.DataFim,
                ValorTotal = valorTotal,
                Status = "Pendente"
            };

            _context.Alugueis.Add(aluguel);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAluguel), new { id = aluguel.Id }, aluguel);
        }

        [HttpPut("{id}/confirmar")]
        public async Task<IActionResult> ConfirmarAluguel(int id)
        {
            var userId = _jwtHelper.GetUserIdFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
            if (userId == 0)
                return Unauthorized();

            var aluguel = await _context.Alugueis
                .Include(a => a.Equipamento)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aluguel == null)
                return NotFound();

            if (aluguel.Equipamento.ProprietarioId != userId)
                return Forbid();

            if (aluguel.Status != "Pendente")
                return BadRequest("Aluguel já foi processado");

            aluguel.Status = "Confirmado";
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/rejeitar")]
        public async Task<IActionResult> RejeitarAluguel(int id)
        {
            var userId = _jwtHelper.GetUserIdFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
            if (userId == 0)
                return Unauthorized();

            var aluguel = await _context.Alugueis
                .Include(a => a.Equipamento)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aluguel == null)
                return NotFound();

            if (aluguel.Equipamento.ProprietarioId != userId)
                return Forbid();

            if (aluguel.Status != "Pendente")
                return BadRequest("Aluguel já foi processado");

            aluguel.Status = "Cancelado";
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/concluir")]
        public async Task<IActionResult> ConcluirAluguel(int id)
        {
            var userId = _jwtHelper.GetUserIdFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
            if (userId == 0)
                return Unauthorized();

            var aluguel = await _context.Alugueis
                .Include(a => a.Equipamento)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aluguel == null)
                return NotFound();

            if (aluguel.Equipamento.ProprietarioId != userId && aluguel.LocatarioId != userId)
                return Forbid();

            if (aluguel.Status != "Confirmado")
                return BadRequest("Aluguel deve estar confirmado para ser concluído");

            aluguel.Status = "Concluido";
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
