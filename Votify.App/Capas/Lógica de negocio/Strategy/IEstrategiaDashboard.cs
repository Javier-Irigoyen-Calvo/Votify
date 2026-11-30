using System.Collections.Generic;
using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Strategy
{
    public interface IEstrategiaDashboard
    {
        DashboardParticipanteDTO CalcularMetricas(Proyecto proyecto, Categoria categoria, List<Voto> votosProyecto, List<Voto> todosLosVotosCategoria, int totalProyectos, int totalVotantesPosibles, int puntosMaximos);
    }
}
