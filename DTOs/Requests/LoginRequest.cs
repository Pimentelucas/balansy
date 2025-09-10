using System.ComponentModel.DataAnnotations;

namespace AluguelEquipamentosApi.DTOs.Requests
{
    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Senha { get; set; }
    }
}
