using System.ComponentModel.DataAnnotations;
using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Presentación.DTO
{
    public class CategoriaDTO
    {
        public int categoriaId { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string nombre { get; set; }
        [Required(ErrorMessage = "La descripción es obligatoria")]
        public string descripcion { get; set; }
        public ICollection<Proyecto> Proyectos { get; set; }
        [Required(ErrorMessage = "El evento al que pertenece es obligatorio")]
        public int eventoId { get; set; }
    }
}
