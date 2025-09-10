using System.ComponentModel.DataAnnotations;

namespace AluguelEquipamentosApi.DTOs.Requests
{
    public class RegisterRequest
    {
        [Required]
        [MaxLength(100)]
        public string Nome { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Senha { get; set; }
    }
}
