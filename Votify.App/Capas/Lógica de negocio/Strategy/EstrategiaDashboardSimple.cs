using System.Collections.Generic;
using System.Linq;
using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Strategy
{
    public class EstrategiaDashboardSimple : IEstrategiaDashboard
    {
        public DashboardParticipanteDTO CalcularMetricas(Proyecto proyecto, Categoria categoria, List<Voto> votosProyecto, List<Voto> todosLosVotosCategoria, int totalProyectos, int totalVotantesPosibles, int puntosMaximos)
        {
            // Calcular Ranking de Posición por cantidad de votos
            var ranking = todosLosVotosCategoria
                .GroupBy(v => v.proyecto.proyectoId)
                .Select(g => new { ProyectoId = g.Key, Votos = g.Count() })
                .OrderByDescending(x => x.Votos)
                .ToList();

            int posicion = ranking.FindIndex(x => x.ProyectoId == proyecto.proyectoId) + 1;

            var distribucionNotas = votosProyecto.Any() ? new List<DistribucionNotaDTO>
            {
                new DistribucionNotaDTO { Nota = "Votos", Cantidad = votosProyecto.Count }
            } : new List<DistribucionNotaDTO>();

            double tasaParticipacion = totalVotantesPosibles > 0 ? (double)votosProyecto.Count / totalVotantesPosibles * 100 : 0;

            var dashboard = new DashboardParticipanteDTO
            {
                ProyectoId = proyecto.proyectoId,
                TituloProyecto = proyecto.titulo,
                NombreEvento = proyecto.evento?.nombre ?? "Evento desconocido",
                NombreCategoria = categoria.nombre,
                PuntuacionMedia = 0, // No aplica
                PosicionRanking = posicion > 0 ? posicion : (ranking.Count + 1),
                TotalProyectosEnCategoria = totalProyectos,
                TotalVotosRecibidos = votosProyecto.Count,
                ModoVotacion = 0, // Simple
                VotosDetallados = votosProyecto.Select(v => v.MapearAVotoDTO()).ToList(),
                DistribucionNotas = distribucionNotas,
                TasaParticipacion = tasaParticipacion
            };

            return dashboard;
        }
    }
}
