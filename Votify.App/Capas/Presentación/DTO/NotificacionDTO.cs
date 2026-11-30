using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Presentación.DTO
{
    public class NotificacionDTO
    {
        public int notificacionId { get; set; }
        public int usuarioId { get; set; }
        public string mensaje { get; set; }
        public string tipo { get; set; }
        public DateTime fechaCreacion { get; set; }
        public bool leida { get; set; }
        public int? eventoId { get; set; }
        public int? categoriaId { get; set; }
    }
}
