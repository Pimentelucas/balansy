using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AluguelEquipamentosApi.Models
{
    public class Avaliacao
    {
        [Key]
        public int Id { get; set; }

        [Range(1, 5)]
        public int Estrelas { get; set; }

        [MaxLength(500)]
        public string Comentario { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        // Relacionamentos
        [ForeignKey("AvaliadorId")]
        public int AvaliadorId { get; set; }
        public Usuario Avaliador { get; set; }

        [ForeignKey("AvaliadoId")]
        public int AvaliadoId { get; set; }
        public Usuario Avaliado { get; set; }

        [ForeignKey("AluguelId")]
        public int AluguelId { get; set; }
        public Aluguel Aluguel { get; set; }
    }
}
