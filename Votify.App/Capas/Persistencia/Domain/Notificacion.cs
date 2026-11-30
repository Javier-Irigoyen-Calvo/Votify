
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Notificacion
    {
        [Key]
        public int notificacionId { get; set; }

        [ForeignKey("usuarioId")]
        public int usuarioId { get; set; }

        
        public virtual Usuario usuario { get; set; }

        public string mensaje { get; set; } 

        public string tipo { get; set; }

        public DateTime fechaCreacion { get; set; }

        public bool leida { get; set; }

        [ForeignKey("eventoId")]
        public int? eventoId { get; set; }
        
        [ForeignKey("categoriaId")]
        public int? categoriaId { get; set; }
    }
}
