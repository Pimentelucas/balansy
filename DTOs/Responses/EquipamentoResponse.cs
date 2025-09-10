namespace AluguelEquipamentosApi.DTOs.Responses
{
    public class EquipamentoResponse
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public decimal PrecoPorPeriodo { get; set; }
        public string Periodo { get; set; }
        public string Categoria { get; set; }
        public string Localizacao { get; set; }
        public List<string> Fotos { get; set; }
        public string ProprietarioNome { get; set; }
    }
}
