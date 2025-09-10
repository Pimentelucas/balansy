using AluguelEquipamentosApi.Data;
using AluguelEquipamentosApi.Models;
using Microsoft.EntityFrameworkCore;
using AluguelEquipamentosApi.Requests; 

namespace AluguelEquipamentosApi.Services
{
    public class UsuarioService
    {
        private readonly AppDbContext _context;

        public UsuarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario> GetUsuarioByIdAsync(int id)
        {
            return await _context.Usuarios.FindAsync(id);
        }

        public async Task<Usuario> UpdateUsuarioAsync(int id, UpdateUsuarioRequest request)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                throw new Exception("Usuário não encontrado");

            usuario.Nome = request.Nome ?? usuario.Nome;
            usuario.Foto = request.Foto ?? usuario.Foto;
            usuario.Localizacao = request.Localizacao ?? usuario.Localizacao;

            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<List<Avaliacao>> GetAvaliacoesByUsuarioAsync(int usuarioId)
        {
            return await _context.Avaliacoes
                .Where(a => a.AvaliadoId == usuarioId)
                .Include(a => a.Avaliador)
                .ToListAsync();
        }

        public async Task<double> GetMediaAvaliacoesAsync(int usuarioId)
        {
            var avaliacoes = await GetAvaliacoesByUsuarioAsync(usuarioId);
            if (!avaliacoes.Any())
                return 0;

            return avaliacoes.Average(a => a.Estrelas);
        }
    }
}
