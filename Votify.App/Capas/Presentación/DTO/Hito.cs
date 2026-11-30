namespace Votify.Capas.Presentación.DTO
{
    public class Hito
    {
        public string Titulo { get; set; } = string.Empty;
        public string Objetivo { get; set; } = string.Empty;
        public List<string> AccionesRecomendadas { get; set; } = new List<string>();
        public string ImpactoEstimado { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string EstadoRecomendado { get; set; } = "Pendiente";
    }
}
