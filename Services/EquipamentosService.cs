using Microsoft.EntityFrameworkCore;
using AluguelEquipamentosApi.Data;
using AluguelEquipamentosApi.Models;
using AluguelEquipamentosApi.DTOs.Requests;
using AluguelEquipamentosApi.DTOs.Responses;

namespace AluguelEquipamentosApi.Services
{
    public class EquipamentosService
    {
        private readonly AppDbContext _context;

        public EquipamentosService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EquipamentoResponse>> GetAllEquipamentos()
        {
            var equipamentos = await _context.Equipamentos
                .Include(e => e.Proprietario)
                .ToListAsync();

            return equipamentos.Select(e => new EquipamentoResponse
            {
                Id = e.Id,
                Titulo = e.Titulo,
                Descricao = e.Descricao,
                PrecoPorPeriodo = e.PrecoPorPeriodo,
                Periodo = e.Periodo,
                Categoria = e.Categoria,
                Localizacao = e.Localizacao,
                Fotos = e.Fotos,
                DataCriacao = e.DataCriacao,
                ProprietarioNome = e.Proprietario.Nome
            }).ToList();
        }

        public async Task<EquipamentoResponse> GetEquipamentoById(int id)
        {
            var equipamento = await _context.Equipamentos
                .Include(e => e.Proprietario)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipamento == null) return null;

            return new EquipamentoResponse
            {
                Id = equipamento.Id,
                Titulo = equipamento.Titulo,
                Descricao = equipamento.Descricao,
                PrecoPorPeriodo = equipamento.PrecoPorPeriodo,
                Periodo = equipamento.Periodo,
                Categoria = equipamento.Categoria,
                Localizacao = equipamento.Localizacao,
                Fotos = equipamento.Fotos,
                DataCriacao = equipamento.DataCriacao,
                ProprietarioNome = equipamento.Proprietario.Nome
            };
        }

        public async Task<EquipamentoResponse> CreateEquipamento(CreateEquipamentoRequest request, int proprietarioId)
        {
            var equipamento = new Equipamento
            {
                Titulo = request.Titulo,
                Descricao = request.Descricao,
                PrecoPorPeriodo = request.PrecoPorPeriodo,
                Periodo = request.Periodo,
                Categoria = request.Categoria,
                Localizacao = request.Localizacao,
                Fotos = request.Fotos ?? new List<string>(),
                ProprietarioId = proprietarioId
            };

            _context.Equipamentos.Add(equipamento);
            await _context.SaveChangesAsync();

            return await GetEquipamentoById(equipamento.Id);
        }

        public async Task<EquipamentoResponse> UpdateEquipamento(int id, UpdateEquipamentoRequest request, int proprietarioId)
        {
            var equipamento = await _context.Equipamentos.FindAsync(id);
            if (equipamento == null || equipamento.ProprietarioId != proprietarioId) return null;

            if (!string.IsNullOrEmpty(request.Titulo)) equipamento.Titulo = request.Titulo;
            if (!string.IsNullOrEmpty(request.Descricao)) equipamento.Descricao = request.Descricao;
            if (request.PrecoPorPeriodo > 0) equipamento.PrecoPorPeriodo = request.PrecoPorPeriodo;
            if (!string.IsNullOrEmpty(request.Periodo)) equipamento.Periodo = request.Periodo;
            if (!string.IsNullOrEmpty(request.Categoria)) equipamento.Categoria = request.Categoria;
            if (!string.IsNullOrEmpty(request.Localizacao)) equipamento.Localizacao = request.Localizacao;
            if (request.Fotos != null) equipamento.Fotos = request.Fotos;

            await _context.SaveChangesAsync();

            return await GetEquipamentoById(id);
        }

        public async Task<bool> DeleteEquipamento(int id, int proprietarioId)
        {
            var equipamento = await _context.Equipamentos.FindAsync(id);
            if (equipamento == null || equipamento.ProprietarioId != proprietarioId) return false;

            _context.Equipamentos.Remove(equipamento);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<EquipamentoResponse>> SearchEquipamentos(string? categoria = null, string? localizacao = null, decimal? precoMax = null)
        {
            var query = _context.Equipamentos
                .Include(e => e.Proprietario)
                .AsQueryable();

            if (!string.IsNullOrEmpty(categoria))
                query = query.Where(e => e.Categoria.Contains(categoria));

            if (!string.IsNullOrEmpty(localizacao))
                query = query.Where(e => e.Localizacao.Contains(localizacao));

            if (precoMax.HasValue)
                query = query.Where(e => e.PrecoPorPeriodo <= precoMax.Value);

            var equipamentos = await query.ToListAsync();

            return equipamentos.Select(e => new EquipamentoResponse
            {
                Id = e.Id,
                Titulo = e.Titulo,
                Descricao = e.Descricao,
                PrecoPorPeriodo = e.PrecoPorPeriodo,
                Periodo = e.Periodo,
                Categoria = e.Categoria,
                Localizacao = e.Localizacao,
                Fotos = e.Fotos,
                DataCriacao = e.DataCriacao,
                ProprietarioNome = e.Proprietario.Nome
            }).ToList();
        }
    }
}
