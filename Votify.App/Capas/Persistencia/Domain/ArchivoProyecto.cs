using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class ArchivoProyecto
    {
        [Key]
        public int archivoProyectoId { get; set; }
        public string nombreArchivo { get; set; }
        public string nombreUnicoArchivo { get; set; }
        public string urlArchivo { get; set; }
        public long tamanoArchivo { get; set; }
        public DateTime fechaSubida { get; set; }
        public int proyectoId { get; set; }
        [ForeignKey("proyectoId")]
        public virtual Proyecto proyecto { get; set; }
    }
}
