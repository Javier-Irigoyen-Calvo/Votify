using System.Collections.Generic;
using System.Linq;
using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Strategy
{
    public class EstrategiaDashboardBaremado : IEstrategiaDashboard
    {
        public DashboardParticipanteDTO CalcularMetricas(Proyecto proyecto, Categoria categoria, List<Voto> votosProyecto, List<Voto> todosLosVotosCategoria, int totalProyectos, int totalVotantesPosibles, int puntosMaximos)
        {
            // Calcular Ranking de Posición
            var ranking = todosLosVotosCategoria
                .GroupBy(v => v.proyecto.proyectoId)
                .Select(g => new { ProyectoId = g.Key, Puntos = g.Sum(v => v.puntuacionFinal) })
                .OrderByDescending(x => x.Puntos)
                .ToList();

            int posicion = ranking.FindIndex(x => x.ProyectoId == proyecto.proyectoId) + 1;

            double puntuacionMedia = votosProyecto.Any() ? votosProyecto.Average(v => v.puntuacionFinal) : 0;

            List<DistribucionNotaDTO> distribucionNotas = new List<DistribucionNotaDTO>();
            if (votosProyecto.Any())
            {
                for (int i = 0; i <= 10; i++)
                {
                    distribucionNotas.Add(new DistribucionNotaDTO { Nota = i.ToString(), Cantidad = 0 });
                }

                var agrupados = votosProyecto.GroupBy(v => (int)System.Math.Truncate(v.puntuacionFinal));
                foreach (var g in agrupados)
                {
                    var item = distribucionNotas.FirstOrDefault(d => d.Nota == g.Key.ToString());
                    if (item != null) item.Cantidad = g.Count();
                }
            }

            string etiquetaConsenso = "Sin suficientes datos";
            if (votosProyecto.Count > 1)
            {
                double varianza = votosProyecto.Average(v => System.Math.Pow(v.puntuacionFinal - puntuacionMedia, 2));
                double desviacion = System.Math.Sqrt(varianza);

                double proporcionDesviacion = desviacion / 10.0;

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
                PuntuacionMedia = puntuacionMedia,
                PosicionRanking = posicion > 0 ? posicion : totalProyectos, // Si no tiene votos, va el último
                TotalProyectosEnCategoria = totalProyectos,
                TotalVotosRecibidos = votosProyecto.Count,
                ModoVotacion = 2, // Baremado
                VotosDetallados = votosProyecto.Select(v => v.MapearAVotoDTO()).ToList(),
                DistribucionNotas = distribucionNotas,
                EtiquetaConsenso = etiquetaConsenso,
                TasaParticipacion = tasaParticipacion
            };

            // Calcular estadísticas por dimensión (Tú vs Media Global)
            var dimensionesProyecto = votosProyecto
                .SelectMany(v => v.DimensionesValor ?? new List<DimensionValor>())
                .GroupBy(d => d.nombre)
                .Select(g => new
                {
                    Nombre = g.Key,
                    MiMedia = g.Average(d => d.valor),
                    Peso = g.First().peso
                }).ToList();

            var dimensionesGlobales = todosLosVotosCategoria
                .SelectMany(v => v.DimensionesValor ?? new List<DimensionValor>())
                .GroupBy(d => d.nombre)
                .Select(g => new
                {
                    Nombre = g.Key,
                    MediaGlobal = g.Average(d => d.valor)
                }).ToDictionary(x => x.Nombre, x => x.MediaGlobal);

            foreach (var dim in dimensionesProyecto)
            {
                dashboard.Dimensiones.Add(new DimensionEstadisticaDTO
                {
                    Nombre = dim.Nombre,
                    MiMedia = dim.MiMedia,
                    MediaGlobal = dimensionesGlobales.ContainsKey(dim.Nombre) ? dimensionesGlobales[dim.Nombre] : 0,
                    Peso = dim.Peso
                });
            }

            if (dimensionesProyecto.Any())
            {
                dashboard.FortalezaDestacada = dimensionesProyecto.OrderByDescending(d => d.MiMedia).First().Nombre;
                dashboard.AreaMejora = dimensionesProyecto.OrderBy(d => d.MiMedia).First().Nombre;
            }
            else
            {
                dashboard.FortalezaDestacada = "Sin datos";
                dashboard.AreaMejora = "Sin datos";
            }

            return dashboard;
        }
    }
}
