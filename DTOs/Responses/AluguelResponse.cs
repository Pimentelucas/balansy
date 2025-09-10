namespace AluguelEquipamentosApi.DTOs.Responses
{
    public class AluguelResponse
    {
        public int Id { get; set; }
        public string EquipamentoTitulo { get; set; }
        public string LocatarioNome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public decimal ValorTotal { get; set; }
        public string Status { get; set; }
    }
}
