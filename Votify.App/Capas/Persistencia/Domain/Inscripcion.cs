using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Inscripcion
    {
        [Key]
        public int inscripcionId { get; set; }
        [ForeignKey("usuarioId")]
        public int usuarioId { get; set; }
        [ForeignKey("eventoId")]
        public int eventoId { get; set; }
        public Rol rol { get; set; }
        public Boolean verificado { get; set; } = false;
        public virtual Usuario usuario { get; set; }
        public virtual Evento evento { get; set; }
    }
}
