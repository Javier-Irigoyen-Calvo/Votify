namespace Votify.Capas.Presentación.DTO
{
    public class HojaRutaDTO
    {
        public string Introduccion { get; set; } = string.Empty;
        public List<Hito> Hitos { get; set; } = new List<Hito>();
        public string Conclusion { get; set; } = string.Empty;
    }
}