using System.ComponentModel.DataAnnotations;

namespace Votify.Capas.Presentación.DTO
{
    public class RankingManualDTO
    {
        public int rankingManualId { get; set; }
        public int votacionId { get; set; }
        public int proyectoId { get; set; }
        public int posicion { get; set; }
        [Required(ErrorMessage = "Debe haber una votación asociada al ranking manual.")]
        public virtual VotacionDTO votacion { get; set; }
        [Required(ErrorMessage = "Debe haber un proyecto asociado al ranking manual.")]
        public virtual ProyectoDTO proyecto { get; set; }
    }
}
