using System.ComponentModel.DataAnnotations;

namespace Votify.Capas.Presentación.DTO
{
    public class InscripcionDTO
    {
        public int inscripcionId { get; set; }
        public int usuarioId { get; set; }
        public int eventoId { get; set; }
        public RolDTO rol { get; set; }
        public Boolean verificado { get; set; } = false;

        [Required(ErrorMessage = "Debe haber un usuario asignado a la inscripción.")]
        public virtual UsuarioDTO usuario { get; set; }
        [Required(ErrorMessage = "Debe haber un evento asignado a la inscripción.")]
        public virtual EventoDTO evento { get; set; }
    }
}
