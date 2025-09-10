using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AluguelEquipamentosApi.Models
{
    public class Aluguel
    {
        [Key]
        public int Id { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }

        [Required]
        public decimal ValorTotal { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } // "Pendente", "Confirmado", "EmAndamento", "Concluido", "Cancelado"

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        // Relacionamentos
        [ForeignKey("EquipamentoId")]
        public int EquipamentoId { get; set; }
        public Equipamento Equipamento { get; set; }

        [ForeignKey("LocatarioId")]
        public int LocatarioId { get; set; }
        public Usuario Locatario { get; set; }

        // Relacionamento com Avaliacao (opcional)
        public Avaliacao Avaliacao { get; set; }
    }
}
