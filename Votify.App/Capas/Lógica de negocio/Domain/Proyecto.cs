using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Proyecto
    {
        public Proyecto()
        {
            this.Categorias = new List<Categoria>();
            this.ArchivosProyecto = new List<ArchivoProyecto>();
        }
        public Proyecto(string titulo, string descripcion, List<Categoria> categorias, int eventoId) : this()
        {
            this.titulo = titulo;
            this.descripcion = descripcion;
            this.eventoId = eventoId;
            this.Categorias = categorias;
        }

        public ProyectoDTO MapearAProyectoDTO()
        {
            var categoriasDto = this.Categorias?.Select(c => c.MapearACategoriaDTO()).ToList() ?? new List<CategoriaDTO>();
            // Evitar incluir la lista completa de proyectos del usuario para romper la recursión
            var usuarioDto = this.usuario != null ? this.usuario.MapearAUsuarioDTO(false) : null;

            return new ProyectoDTO
            {
                proyectoId = this.proyectoId,
                Titulo = this.titulo,
                Descripcion = this.descripcion,
                EventoId = this.eventoId,
                Categorias = categoriasDto,
                Usuario = usuarioDto,
                usuarioId = usuarioDto?.usuarioId ?? this.usuarioId,
                urlPortada = this.urlPortada,
                nombreUnicoPortada = this.nombreUnicoPortada,
                ArchivosProyecto = this.ArchivosProyecto?.Select(a => a.MapearAArchivoProyectoDTO()).ToList() ?? new List<ArchivoProyectoDTO>()
            };
        }
    }
}