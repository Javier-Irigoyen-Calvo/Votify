using System.ComponentModel.DataAnnotations;

namespace Votify.Capas.Presentación.DTO
{
    public class ArchivoProyectoDTO
    {
        public int archivoProyectoId { get; set; }
        public string nombreArchivo { get; set; }
        public string nombreUnicoArchivo { get; set; }
        public string urlArchivo { get; set; }
        public long tamanoArchivo { get; set; }
        public DateTime fechaSubida { get; set; }
        public int proyectoId { get; set; }
    }
}
