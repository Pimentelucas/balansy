using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AluguelEquipamentosApi.Data;
using AluguelEquipamentosApi.DTOs.Requests;
using AluguelEquipamentosApi.DTOs.Responses;
using AluguelEquipamentosApi.Helpers;

namespace AluguelEquipamentosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtHelper _jwtHelper;

        public UsuariosController(AppDbContext context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = _jwtHelper.GetUserIdFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
            if (userId == 0) return Unauthorized();

            var usuario = await _context.Usuarios.FindAsync(userId);
            if (usuario == null) return NotFound();

            var response = new UsuarioResponse
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Foto = usuario.Foto,
                Localizacao = usuario.Localizacao,
                DataCriacao = usuario.DataCriacao
            };

            return Ok(response);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUsuarioRequest request)
        {
            var userId = _jwtHelper.GetUserIdFromToken(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
            if (userId == 0) return Unauthorized();

            var usuario = await _context.Usuarios.FindAsync(userId);
            if (usuario == null) return NotFound();

            if (!string.IsNullOrEmpty(request.Nome)) usuario.Nome = request.Nome;
            if (!string.IsNullOrEmpty(request.Foto)) usuario.Foto = request.Foto;
            if (!string.IsNullOrEmpty(request.Localizacao)) usuario.Localizacao = request.Localizacao;

            await _context.SaveChangesAsync();

            var response = new UsuarioResponse
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Foto = usuario.Foto,
                Localizacao = usuario.Localizacao,
                DataCriacao = usuario.DataCriacao
            };

            return Ok(response);
        }
    }
}
