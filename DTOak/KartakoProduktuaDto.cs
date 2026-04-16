namespace _2MG3_2Erronka_WebOrriaAPI.DTOak
{
    public class KartakoProduktuaDto
    {
        public int Id { get; set; }
        public string Izena { get; set; } = string.Empty;
        public double Prezioa { get; set; }
        public int Stock { get; set; }
        public int MotaId { get; set; }
        public string Kategoria { get; set; } = string.Empty;
        public List<string> Osagaiak { get; set; } = [];
    }
}
