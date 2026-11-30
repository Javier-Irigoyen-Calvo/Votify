using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Categoria
    {
        public Categoria()
        {
            this.Proyectos = new List<Proyecto>();
            this.nombre = string.Empty;
            this.descripcion = string.Empty;
        }

        public Categoria(string nombreCategoria, string descripcion, Evento evento)
        {
            this.Proyectos = new List<Proyecto>();
            this.evento = evento;
            this.nombre = nombreCategoria;
            this.descripcion = descripcion;
        }

        public CategoriaDTO MapearACategoriaDTO()
        {
            return new CategoriaDTO
            {
                categoriaId = this.categoriaId,
                nombre = this.nombre,
                descripcion = this.descripcion,
                Proyectos = this.Proyectos,
                eventoId = this.eventoId
            };
        }
    }
}   
