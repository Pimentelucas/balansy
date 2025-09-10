using AluguelEquipamentosApi.Data;
using AluguelEquipamentosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AluguelEquipamentosApi.Services
{
    public class AluguelService
    {
        private readonly AppDbContext _context;

        public AluguelService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Aluguel> CreateAluguelAsync(CreateAluguelRequest request, int locatarioId)
        {
            var equipamento = await _context.Equipamentos.FindAsync(request.EquipamentoId);
            if (equipamento == null)
                throw new Exception("Equipamento não encontrado");

            var aluguel = new Aluguel
            {
                DataInicio = request.DataInicio,
                DataFim = request.DataFim,
                ValorTotal = equipamento.PrecoPorPeriodo * (request.DataFim - request.DataInicio).Days,
                Status = "Pendente",
                EquipamentoId = request.EquipamentoId,
                LocatarioId = locatarioId
            };

            _context.Alugueis.Add(aluguel);
            await _context.SaveChangesAsync();
            return aluguel;
        }

        public async Task<List<Aluguel>> GetAlugueisByUsuarioAsync(int usuarioId)
        {
            return await _context.Alugueis
                .Include(a => a.Equipamento)
                .Include(a => a.Locatario)
                .Where(a => a.LocatarioId == usuarioId || a.Equipamento.ProprietarioId == usuarioId)
                .ToListAsync();
        }

        public async Task<Aluguel> ConfirmarAluguelAsync(int aluguelId, int proprietarioId)
        {
            var aluguel = await _context.Alugueis
                .Include(a => a.Equipamento)
                .FirstOrDefaultAsync(a => a.Id == aluguelId);

            if (aluguel == null)
                throw new Exception("Aluguel não encontrado");

            if (aluguel.Equipamento.ProprietarioId != proprietarioId)
                throw new Exception("Acesso negado");

            aluguel.Status = "Confirmado";
            await _context.SaveChangesAsync();
            return aluguel;
        }

        public async Task<Aluguel> RejeitarAluguelAsync(int aluguelId, int proprietarioId)
        {
            var aluguel = await _context.Alugueis
                .Include(a => a.Equipamento)
                .FirstOrDefaultAsync(a => a.Id == aluguelId);

            if (aluguel == null)
                throw new Exception("Aluguel não encontrado");

            if (aluguel.Equipamento.ProprietarioId != proprietarioId)
                throw new Exception("Acesso negado");

            aluguel.Status = "Rejeitado";
            await _context.SaveChangesAsync();
            return aluguel;
        }
    }
}
