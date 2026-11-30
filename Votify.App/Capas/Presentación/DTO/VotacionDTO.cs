using System.ComponentModel.DataAnnotations;
using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Presentación.DTO
{
    public class VotacionDTO
    {
        public int votacionId { get; set; }
        public string nombre { get; set; }
        [Required(ErrorMessage = "El voto debe estar asignado a una categoría.")]
        public CategoriaDTO categoria { get; set; }
        public int modoVotacion { get; set; }
        public int plantillaBaremosAsignada { get; set; }
        public int tipoJurado { get; set; }
        public int votosTotales { get; set; }
        public Boolean comentarios { get; set; }
        public Boolean comentariosObligatorios { get; set; }
        public Boolean votosAnonimos { get; set; }
        public Boolean autovoto { get; set; }
        public Boolean pausada { get; set; }
        [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
        public DateTime fechaHoraInicio { get; set; }
        [Required(ErrorMessage = "La fecha de fin es obligatoria")]
        public DateTime fechaHoraFin { get; set; }
        public int puntosMaximos { get; set; } //De momento solo se utiliza para el modo de votación de puntuación
        public virtual List<PremioDTO> Premios { get; set; } = new List<PremioDTO>();
    }
}
