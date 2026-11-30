using System.ComponentModel.DataAnnotations;
namespace Votify.Capas.Presentación.DTO
{
    public class ProyectoDTO
    {
        public int proyectoId { get; set; }
        [Required(ErrorMessage = "El título del proyecto es obligatorio")]
        public string Titulo { get; set; }
        [Required(ErrorMessage = "La descripción del proyecto es obligatoria")]
        public string Descripcion { get; set; }
        public int usuarioId { get; set; }
        public virtual UsuarioDTO Usuario { get; set; }

        // Validación de las categorías manual en CrearProyecto.razor, porque si pongo Required, solo comprueba que la lista no es nula. Si estuviera vacía, no saltaría el error.
        public List<CategoriaDTO> Categorias { get; set; } = new List<CategoriaDTO>();
        public int EventoId { get; set; }

        [Required(ErrorMessage = "La imagen de portada es obligatoria")]
        public string urlPortada { get; set; }
        public string nombreUnicoPortada { get; set; }
        public virtual List<ArchivoProyectoDTO> ArchivosProyecto { get; set; } = new List<ArchivoProyectoDTO>();
    }
}
