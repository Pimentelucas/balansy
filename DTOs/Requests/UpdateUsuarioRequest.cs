using System.ComponentModel.DataAnnotations;

namespace AluguelEquipamentosApi.DTOs.Requests
{
    public class UpdateUsuarioRequest
    {
        [MaxLength(100)]
        public string Nome { get; set; }

        [MaxLength(500)]
        public string Foto { get; set; }

        [MaxLength(200)]
        public string Localizacao { get; set; }
    }
}
