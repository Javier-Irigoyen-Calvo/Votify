using System.Collections.Generic;
using System.Linq;
using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Strategy
{
    public class EstrategiaDashboardPuntuacion : IEstrategiaDashboard
    {
        public DashboardParticipanteDTO CalcularMetricas(Proyecto proyecto, Categoria categoria, List<Voto> votosProyecto, List<Voto> todosLosVotosCategoria, int totalProyectos, int totalVotantesPosibles, int puntosMaximos)
        {
            // Calcular Ranking de Posición por total de puntos recibidos
            var ranking = todosLosVotosCategoria
                .GroupBy(v => v.proyecto.proyectoId)
                .Select(g => new { ProyectoId = g.Key, Puntos = g.Sum(v => v.puntuacion) })
                .OrderByDescending(x => x.Puntos)
                .ToList();

            int posicion = ranking.FindIndex(x => x.ProyectoId == proyecto.proyectoId) + 1;

            double puntuacionTotal = votosProyecto.Any() ? votosProyecto.Sum(v => v.puntuacion) : 0;
            double puntuacionMedia = votosProyecto.Any() ? votosProyecto.Average(v => v.puntuacion) : 0;

            List<DistribucionNotaDTO> distribucionNotas = new List<DistribucionNotaDTO>();
            if (votosProyecto.Any())
            {
                if (puntosMaximos > 10)
                {
                    int tamanoIntervalo = (int)System.Math.Ceiling((double)puntosMaximos / 10);
                    if (tamanoIntervalo < 1) tamanoIntervalo = 1;

                    for (int i = 1; i <= 10; i++)
                    {
                        int min = (i - 1) * tamanoIntervalo + 1;
                        int max = i * tamanoIntervalo;
                        if (i == 1) min = 0;
                        distribucionNotas.Add(new DistribucionNotaDTO { Nota = $"{min}-{max}", Cantidad = 0 });
                    }

                    var agrupados = votosProyecto
                        .GroupBy(v => {
                            int index = (int)System.Math.Ceiling((double)v.puntuacion / tamanoIntervalo);
                            if (index <= 0) index = 1;
                            if (index > 10) index = 10;
                            return index;
                        });

                    foreach (var g in agrupados)
                    {
                        distribucionNotas[g.Key - 1].Cantidad = g.Count();
                    }
                }
                else
                {
                    int maxRango = puntosMaximos > 0 ? puntosMaximos : 10;
                    for (int i = 0; i <= maxRango; i++)
                    {
                        distribucionNotas.Add(new DistribucionNotaDTO { Nota = i.ToString(), Cantidad = 0 });
                    }

                    var agrupados = votosProyecto.GroupBy(v => v.puntuacion);
                    foreach (var g in agrupados)
                    {
                        var item = distribucionNotas.FirstOrDefault(d => d.Nota == g.Key.ToString());
                        if (item != null) item.Cantidad = g.Count();
                    }
                }
            }

            string etiquetaConsenso = "Sin suficientes datos";
            if (votosProyecto.Count > 1)
            {
                double varianza = votosProyecto.Average(v => System.Math.Pow(v.puntuacion - puntuacionMedia, 2));
                double desviacion = System.Math.Sqrt(varianza);

                double proporcionDesviacion = desviacion / (puntosMaximos > 0 ? puntosMaximos : 10);

                if (proporcionDesviacion <= 0.15) etiquetaConsenso = "Alto consenso";
                else if (proporcionDesviacion <= 0.30) etiquetaConsenso = "Consenso moderado";
                else etiquetaConsenso = "Alta polarización";
            }

            double tasaParticipacion = totalVotantesPosibles > 0 ? (double)votosProyecto.Count / totalVotantesPosibles * 100 : 0;

            var dashboard = new DashboardParticipanteDTO
            {
                ProyectoId = proyecto.proyectoId,
                TituloProyecto = proyecto.titulo,
                NombreEvento = proyecto.evento?.nombre ?? "Evento desconocido",
                NombreCategoria = categoria.nombre,
                PuntuacionMedia = puntuacionTotal,
                PosicionRanking = posicion > 0 ? posicion : totalProyectos,
                TotalProyectosEnCategoria = totalProyectos,
                TotalVotosRecibidos = votosProyecto.Count,
                ModoVotacion = 1, // Puntos
                VotosDetallados = votosProyecto.Select(v => v.MapearAVotoDTO()).ToList(),
                DistribucionNotas = distribucionNotas,
                EtiquetaConsenso = etiquetaConsenso,
                TasaParticipacion = tasaParticipacion
            };

            return dashboard;
        }
    }
}
