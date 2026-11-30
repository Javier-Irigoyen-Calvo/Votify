using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Strategy
{
    public interface IEstrategiaVotosDisponibles
    {
        bool RequiereVotosRealizados { get; }
        bool RequierePuntosGastados { get; }
        bool RequiereTotalProyectosCategoria { get; }

        int Calcular(
            VotacionDTO votacion,
            int votosRealizados,
            int puntosGastados,
            int totalProyectosCategoria);
    }
}
