using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class RankingManual
    {
        [Key]
        public int rankingManualId { get; set; }
        [ForeignKey("votacionId")]
        public int votacionId { get; set; }
        public Votacion votacion { get; set; }
        [ForeignKey("proyectoId")]
        public int proyectoId { get; set; }
        public Proyecto proyecto { get; set; }
        public int posicion { get; set; }
    }
}
