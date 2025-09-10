namespace AluguelEquipamentosApi.DTOs.Responses
{
    public class AvaliacaoResponse
    {
        public int Id { get; set; }
        public int Estrelas { get; set; }
        public string Comentario { get; set; }
        public DateTime DataCriacao { get; set; }
        public string AvaliadorNome { get; set; }
        public string AvaliadoNome { get; set; }
    }
}
