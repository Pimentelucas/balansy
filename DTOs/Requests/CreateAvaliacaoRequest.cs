namespace AluguelEquipamentosApi.DTOs.Requests
{
    public class CreateAvaliacaoRequest
    {
        public int Estrelas { get; set; }
        public string Comentario { get; set; }
        public int AluguelId { get; set; }
    }
}
