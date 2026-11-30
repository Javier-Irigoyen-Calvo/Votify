using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Strategy
{
    public class EstrategiaVotosDisponiblesSimple : IEstrategiaVotosDisponibles
    {
        public bool RequiereVotosRealizados => true;
        public bool RequierePuntosGastados => false;
        public bool RequiereTotalProyectosCategoria => false;

        public int Calcular(VotacionDTO votacion, int votosRealizados, int puntosGastados, int totalProyectosCategoria)
        {
            return Math.Max(0, votacion.votosTotales - votosRealizados);
        }
    }
}
