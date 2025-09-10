using System.ComponentModel.DataAnnotations;

namespace AluguelEquipamentosApi.DTOs.Requests
{
    public class CreateEquipamentoRequest
    {
        [Required]
        [MaxLength(200)]
        public string Titulo { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Descricao { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal PrecoPorPeriodo { get; set; }

        [MaxLength(50)]
        public string Periodo { get; set; } = "Dia";

        [MaxLength(100)]
        public string Categoria { get; set; }

        [MaxLength(200)]
        public string Localizacao { get; set; }

        public List<string> Fotos { get; set; } = new List<string>();
    }
}
