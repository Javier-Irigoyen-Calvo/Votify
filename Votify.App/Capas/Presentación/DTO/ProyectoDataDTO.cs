namespace Votify.Capas.Presentación.DTO
{
    public class ProyectoDataDTO
    {
        public ProyectoDTO Proyecto { get; set; } = new ProyectoDTO();
        public string Autor { get; set; } = string.Empty;
        public double NotaMedia { get; set; }
        public List<VotoDTO> Votos { get; set; } = new List<VotoDTO>();
    }
}