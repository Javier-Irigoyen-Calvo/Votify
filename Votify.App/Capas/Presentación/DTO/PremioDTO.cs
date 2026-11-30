using System.ComponentModel.DataAnnotations;

namespace Votify.Capas.Presentación.DTO
{
    public class PremioDTO
    {
        public int premioId { get; set; }

        [Required(ErrorMessage = "El nombre del premio es obligatorio")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "La descripción del premio es obligatoria")]
        public string descripcion { get; set; }

        public virtual UsuarioDTO ganador { get; set; }
        public virtual VotacionDTO votacion { get; set; }
    }
}