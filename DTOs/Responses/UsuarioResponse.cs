namespace AluguelEquipamentosApi.DTOs.Responses
{
    public class UsuarioResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Foto { get; set; }
        public string Localizacao { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}
