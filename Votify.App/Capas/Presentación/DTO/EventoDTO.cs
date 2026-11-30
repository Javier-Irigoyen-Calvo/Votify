using Votify.Capas.Lógica_de_negocio.Domain;
using System.ComponentModel.DataAnnotations;

namespace Votify.Capas.Presentación.DTO
{
    public abstract class EventoDTO : IValidatableObject
    {
        public int eventoId { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string nombre { get; set; }
        [Required(ErrorMessage = "La descripción es obligatoria")]
        public string descripcion { get; set; }

        public virtual ICollection<Categoria> Categorias { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
        public DateTime fechaHoraInicio { get; set; }
        [Required(ErrorMessage = "La fecha de fin es obligatoria")]

        public DateTime fechaHoraFin { get; set; }

        [Range(3, int.MaxValue, ErrorMessage = "El número de participantes debe ser mayor o igual a 3")]
        public int maxParticipantes { get; set; } = 3;

        public int? PlantillaBaremoAsignada { get; set; }

        [Required(ErrorMessage = "La contraseña del Administrador es obligatoria")]
        public string contraAdmin { get; set; }
        [Required(ErrorMessage = "La contraseña del Jurado es obligatoria")]
        public string contraJurado { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (fechaHoraFin <= fechaHoraInicio)
            {
                yield return new ValidationResult(
                    "El evento tiene que empezar antes y acabar después",
                    new[] { nameof(fechaHoraFin) }
                );
            }
        }

        public int modoVotacion { get; set; } // 1 simple, 2 numérica
        public bool votosAnonimos { get; set; }
        public bool estadoFinalizado { get; set; }
        public bool notificaciones { get; set; } = true;
    }
}
