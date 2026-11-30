using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Lógica_de_negocio.Strategy;
using Xunit;

namespace Pruebas
{
    public class PruebasEstrategiasDashboard
    {
        private static EventoPred CrearEvento()
        {
            return new EventoPred("Hackathon", "Evento de prueba", DateTime.Today, DateTime.Today.AddDays(1), 20, "admin", "jurado")
            {
                eventoId = 1
            };
        }

        private static Categoria CrearCategoria(EventoPred evento)
        {
            return new Categoria
            {
                categoriaId = 10,
                nombre = "Innovacion",
                evento = evento,
                eventoId = evento.eventoId
            };
        }

        private static Proyecto CrearProyecto(int id, string titulo, EventoPred evento)
        {
            return new Proyecto
            {
                proyectoId = id,
                titulo = titulo,
                descripcion = $"Descripcion {titulo}",
                evento = evento,
                eventoId = evento.eventoId,
                urlPortada = "https://test/portada.png",
                nombreUnicoPortada = "portada.png"
            };
        }

        private static Voto CrearVotoPuntuacion(Proyecto proyecto, int puntuacion)
        {
            return new Voto
            {
                proyecto = proyecto,
                puntuacion = puntuacion,
                puntuacionFinal = puntuacion,
                comentario = ""
            };
        }

        private static Voto CrearVotoBaremado(Proyecto proyecto, double puntuacionFinal, params DimensionValor[] dimensiones)
        {
            return new Voto
            {
                proyecto = proyecto,
                puntuacionFinal = puntuacionFinal,
                DimensionesValor = dimensiones.ToList(),
                comentario = ""
            };
        }

        [Fact]
        public void EstrategiaDashboardSimple_CalcularMetricas_RankeaPorCantidadDeVotos()
        {
            var evento = CrearEvento();
            var categoria = CrearCategoria(evento);
            var proyectoAnalizado = CrearProyecto(1, "EcoApp", evento);
            var proyectoCompetidor = CrearProyecto(2, "HealthApp", evento);
            var votosProyecto = new List<Voto>
            {
                CrearVotoPuntuacion(proyectoAnalizado, 1),
                CrearVotoPuntuacion(proyectoAnalizado, 1)
            };
            var todosLosVotos = votosProyecto.Concat(new List<Voto>
            {
                CrearVotoPuntuacion(proyectoCompetidor, 1),
                CrearVotoPuntuacion(proyectoCompetidor, 1),
                CrearVotoPuntuacion(proyectoCompetidor, 1)
            }).ToList();
            var estrategia = new EstrategiaDashboardSimple();

            var dashboard = estrategia.CalcularMetricas(proyectoAnalizado, categoria, votosProyecto, todosLosVotos, 2, 4, 10);

            Assert.Equal(0, dashboard.ModoVotacion);
            Assert.Equal(2, dashboard.TotalVotosRecibidos);
            Assert.Equal(2, dashboard.PosicionRanking);
            Assert.Equal(0, dashboard.PuntuacionMedia);
            Assert.Equal(50, dashboard.TasaParticipacion);
            Assert.Single(dashboard.DistribucionNotas);
            Assert.Equal("Votos", dashboard.DistribucionNotas[0].Nota);
            Assert.Equal(2, dashboard.DistribucionNotas[0].Cantidad);
        }

        [Fact]
        public void EstrategiaDashboardPuntuacion_CalcularMetricas_SumaPuntosYCalculaConsenso()
        {
            var evento = CrearEvento();
            var categoria = CrearCategoria(evento);
            var proyectoAnalizado = CrearProyecto(1, "EcoApp", evento);
            var proyectoCompetidor = CrearProyecto(2, "HealthApp", evento);
            var votosProyecto = new List<Voto>
            {
                CrearVotoPuntuacion(proyectoAnalizado, 4),
                CrearVotoPuntuacion(proyectoAnalizado, 6)
            };
            var todosLosVotos = votosProyecto.Concat(new List<Voto>
            {
                CrearVotoPuntuacion(proyectoCompetidor, 9)
            }).ToList();
            var estrategia = new EstrategiaDashboardPuntuacion();

            var dashboard = estrategia.CalcularMetricas(proyectoAnalizado, categoria, votosProyecto, todosLosVotos, 2, 5, 10);

            Assert.Equal(1, dashboard.ModoVotacion);
            Assert.Equal(10, dashboard.PuntuacionMedia);
            Assert.Equal(1, dashboard.PosicionRanking);
            Assert.Equal(2, dashboard.TotalVotosRecibidos);
            Assert.Equal(40, dashboard.TasaParticipacion);
            Assert.Equal("Alto consenso", dashboard.EtiquetaConsenso);
            Assert.Equal(1, dashboard.DistribucionNotas.Single(d => d.Nota == "4").Cantidad);
            Assert.Equal(1, dashboard.DistribucionNotas.Single(d => d.Nota == "6").Cantidad);
        }

        [Fact]
        public void EstrategiaDashboardPuntuacion_CalcularMetricas_SinVotos_NoFallaYDevuelveValoresNeutros()
        {
            var evento = CrearEvento();
            var categoria = CrearCategoria(evento);
            var proyectoAnalizado = CrearProyecto(1, "EcoApp", evento);
            var estrategia = new EstrategiaDashboardPuntuacion();

            var dashboard = estrategia.CalcularMetricas(proyectoAnalizado, categoria, new List<Voto>(), new List<Voto>(), 3, 0, 10);

            Assert.Equal(0, dashboard.PuntuacionMedia);
            Assert.Equal(3, dashboard.PosicionRanking);
            Assert.Equal(0, dashboard.TotalVotosRecibidos);
            Assert.Equal(0, dashboard.TasaParticipacion);
            Assert.Equal("Sin suficientes datos", dashboard.EtiquetaConsenso);
            Assert.Empty(dashboard.DistribucionNotas);
        }

        [Fact]
        public void EstrategiaDashboardBaremado_CalcularMetricas_CalculaMediaRankingYDimensiones()
        {
            var evento = CrearEvento();
            var categoria = CrearCategoria(evento);
            var proyectoAnalizado = CrearProyecto(1, "EcoApp", evento);
            var proyectoCompetidor = CrearProyecto(2, "HealthApp", evento);
            var votosProyecto = new List<Voto>
            {
                CrearVotoBaremado(
                    proyectoAnalizado,
                    7,
                    new DimensionValor("Innovacion", 0.6, 8, ""),
                    new DimensionValor("Diseno", 0.4, 4, "")),
                CrearVotoBaremado(
                    proyectoAnalizado,
                    5,
                    new DimensionValor("Innovacion", 0.6, 6, ""),
                    new DimensionValor("Diseno", 0.4, 6, ""))
            };
            var todosLosVotos = votosProyecto.Concat(new List<Voto>
            {
                CrearVotoBaremado(
                    proyectoCompetidor,
                    8,
                    new DimensionValor("Innovacion", 0.6, 10, ""),
                    new DimensionValor("Diseno", 0.4, 7, ""))
            }).ToList();
            var estrategia = new EstrategiaDashboardBaremado();

            var dashboard = estrategia.CalcularMetricas(proyectoAnalizado, categoria, votosProyecto, todosLosVotos, 2, 4, 10);

            Assert.Equal(2, dashboard.ModoVotacion);
            Assert.Equal(6, dashboard.PuntuacionMedia);
            Assert.Equal(1, dashboard.PosicionRanking);
            Assert.Equal(50, dashboard.TasaParticipacion);
            Assert.Equal("Alto consenso", dashboard.EtiquetaConsenso);
            Assert.Equal("Innovacion", dashboard.FortalezaDestacada);
            Assert.Equal("Diseno", dashboard.AreaMejora);
            Assert.Equal(2, dashboard.Dimensiones.Count);
            Assert.Equal(7, dashboard.Dimensiones.Single(d => d.Nombre == "Innovacion").MiMedia);
            Assert.Equal(8, dashboard.Dimensiones.Single(d => d.Nombre == "Innovacion").MediaGlobal);
            Assert.Equal(5, dashboard.Dimensiones.Single(d => d.Nombre == "Diseno").MiMedia);
        }

        [Fact]
        public void EstrategiaDashboardBaremado_CalcularMetricas_SinDimensiones_IndicaSinDatos()
        {
            var evento = CrearEvento();
            var categoria = CrearCategoria(evento);
            var proyectoAnalizado = CrearProyecto(1, "EcoApp", evento);
            var votosProyecto = new List<Voto>
            {
                CrearVotoBaremado(proyectoAnalizado, 6)
            };
            var estrategia = new EstrategiaDashboardBaremado();

            var dashboard = estrategia.CalcularMetricas(proyectoAnalizado, categoria, votosProyecto, votosProyecto, 1, 2, 10);

            Assert.Empty(dashboard.Dimensiones);
            Assert.Equal("Sin datos", dashboard.FortalezaDestacada);
            Assert.Equal("Sin datos", dashboard.AreaMejora);
        }
    }
}