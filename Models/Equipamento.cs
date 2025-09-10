using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AluguelEquipamentosApi.Models
{
    public class Equipamento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Titulo { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Descricao { get; set; }

        [Required]
        public decimal PrecoPorPeriodo { get; set; } // Preço por dia/semana/mês

        [MaxLength(50)]
        public string Periodo { get; set; } // "Dia", "Semana", "Mês"

        [MaxLength(100)]
        public string Categoria { get; set; } // Ferramentas, Eletrodomésticos, etc.

        [MaxLength(200)]
        public string Localizacao { get; set; }

        public List<string> Fotos { get; set; } = new List<string>(); // URLs das fotos

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        // Relacionamento com Usuario
        [ForeignKey("ProprietarioId")]
        public int ProprietarioId { get; set; }
        public Usuario Proprietario { get; set; }

        // Relacionamentos
        public ICollection<Aluguel> Alugueis { get; set; }
    }
}
