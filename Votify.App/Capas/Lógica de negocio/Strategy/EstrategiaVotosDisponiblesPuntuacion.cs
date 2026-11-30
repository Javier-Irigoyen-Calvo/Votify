using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Strategy
{
    public class EstrategiaVotosDisponiblesPuntuacion : IEstrategiaVotosDisponibles
    {
        public bool RequiereVotosRealizados => false;
        public bool RequierePuntosGastados => true;
        public bool RequiereTotalProyectosCategoria => false;

        public int Calcular(VotacionDTO votacion, int votosRealizados, int puntosGastados, int totalProyectosCategoria)
        {
            return Math.Max(0, votacion.puntosMaximos - puntosGastados);
        }
    }
}
