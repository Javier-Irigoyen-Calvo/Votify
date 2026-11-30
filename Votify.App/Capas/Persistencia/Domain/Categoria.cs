using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Categoria
    {
        [Key]
        public int categoriaId { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public ICollection<Proyecto> Proyectos { get; set; }

        public int eventoId { get; set; }
        [ForeignKey("eventoId")]
        public virtual Evento evento { get; set; }
    }
}   
