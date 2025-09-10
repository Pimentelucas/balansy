using System.ComponentModel.DataAnnotations;

namespace AluguelEquipamentosApi.DTOs.Requests
{
    public class CreateAluguelRequest
    {
        [Required]
        public int EquipamentoId { get; set; }

        [Required]
        public DateTime DataInicio { get; set; }

        [Required]
        public DateTime DataFim { get; set; }
    }
}
