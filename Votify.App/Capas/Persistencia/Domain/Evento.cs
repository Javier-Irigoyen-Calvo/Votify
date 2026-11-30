using System.ComponentModel.DataAnnotations;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public abstract partial class Evento
    {
        [Key]
        public int eventoId { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public int? PlantillaBaremoAsignada { get; set; }

        public int maxParticipantes { get; set; }
        public virtual ICollection<Proyecto> Proyectos { get; set; }
        public virtual ICollection<Categoria> Categorias { get; set; }
        public DateTime fechaHoraInicio { get; set; }
        public DateTime fechaHoraFin { get; set; }

        public string contraAdmin { get; set; }
        public string contraJurado { get; set; }
        public bool estadoFinalizado { get; set; }
        public bool notificaciones { get; set; } = true;
    }
}
