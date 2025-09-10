using System.ComponentModel.DataAnnotations;

namespace AluguelEquipamentosApi.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string SenhaHash { get; set; }

        [MaxLength(500)]
        public string Foto { get; set; } // URL da foto

        [MaxLength(200)]
        public string Localizacao { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        // Relacionamentos
        public ICollection<Equipamento> Equipamentos { get; set; }
        public ICollection<Aluguel> AlugueisComoLocador { get; set; }
        public ICollection<Aluguel> AlugueisComoLocatario { get; set; }
        public ICollection<Avaliacao> AvaliacoesRecebidas { get; set; }
        public ICollection<Avaliacao> AvaliacoesDadas { get; set; }
    }
}
