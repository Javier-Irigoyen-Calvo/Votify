using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Proyecto
    {
        [Key]
        public int proyectoId { get; set; }
        public string titulo { get; set; }
        public string descripcion { get; set; }
        [ForeignKey("usuarioId")]
        public int usuarioId { get; set; }
        public virtual Usuario usuario { get; set; }

        public virtual ICollection<Categoria> Categorias { get; set; }
        [ForeignKey("eventoId")]
        public int eventoId { get; set; }
        public virtual Evento evento { get; set; }

        public string urlPortada { get; set; }
        public string nombreUnicoPortada { get; set; } // Se debe guardar en Supabase con un nombre único por si coincidieran. Este nombre único se necesita para eliminar imágenes.
        public ICollection<ArchivoProyecto> ArchivosProyecto { get; set; }
    }
}
    