using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class RankingManual
    {
        public RankingManual()
        {

        }

        public RankingManual(int votacionId, int proyectoId, int posicion)
        {
            this.votacionId = votacionId;
            this.proyectoId = proyectoId;
            this.posicion = posicion;
        }

        public RankingManualDTO MapearARankingManualDTO()
        {
            return new RankingManualDTO
            {
                rankingManualId = this.rankingManualId,
                votacionId = this.votacionId,
                proyectoId = this.proyectoId,
                posicion = this.posicion,
                votacion = this.votacion?.MapearAVotacionDTO(),
                proyecto = this.proyecto?.MapearAProyectoDTO()
            };
        }
    }
}
