using Votify.Capas.Lógica_de_negocio.Factory;
using Votify.Capas.Lógica_de_negocio.Strategy;
using Votify.Capas.Presentación.DTO;
using Xunit;

namespace Pruebas
{
    public class PruebasEstrategiasVotosDisponibles
    {
        [Fact]
        public void EstrategiaVotosDisponiblesSimple_Calcular_RestaVotosRealizados()
        {
            var estrategia = new EstrategiaVotosDisponiblesSimple();
            var votacion = new VotacionDTO { votosTotales = 3 };

            int disponibles = estrategia.Calcular(votacion, votosRealizados: 1, puntosGastados: 0, totalProyectosCategoria: 0);

            Assert.True(estrategia.RequiereVotosRealizados);
            Assert.Equal(2, disponibles);
        }

        [Fact]
        public void EstrategiaVotosDisponiblesSimple_Calcular_NoDevuelveNegativos()
        {
            var estrategia = new EstrategiaVotosDisponiblesSimple();
            var votacion = new VotacionDTO { votosTotales = 3 };

            int disponibles = estrategia.Calcular(votacion, votosRealizados: 5, puntosGastados: 0, totalProyectosCategoria: 0);

            Assert.Equal(0, disponibles);
        }

        [Fact]
        public void EstrategiaVotosDisponiblesPuntuacion_Calcular_RestaPuntosGastados()
        {
            var estrategia = new EstrategiaVotosDisponiblesPuntuacion();
            var votacion = new VotacionDTO { puntosMaximos = 100 };

            int disponibles = estrategia.Calcular(votacion, votosRealizados: 0, puntosGastados: 35, totalProyectosCategoria: 0);

            Assert.True(estrategia.RequierePuntosGastados);
            Assert.False(estrategia.RequiereVotosRealizados);
            Assert.Equal(65, disponibles);
        }

        [Fact]
        public void EstrategiaVotosDisponiblesBaremado_Calcular_UsaTotalProyectosCategoria()
        {
            var estrategia = new EstrategiaVotosDisponiblesBaremado();
            var votacion = new VotacionDTO();

            int disponibles = estrategia.Calcular(votacion, votosRealizados: 2, puntosGastados: 0, totalProyectosCategoria: 5);

            Assert.True(estrategia.RequiereTotalProyectosCategoria);
            Assert.Equal(3, disponibles);
        }

        [Fact]
        public void EstrategiaVotosDisponiblesSimpleCreator_Crear_DevuelveEstrategiaSimple()
        {
            var creator = new EstrategiaVotosDisponiblesSimpleCreator();

            var estrategia = creator.Crear();

            Assert.IsType<EstrategiaVotosDisponiblesSimple>(estrategia);
        }

        [Fact]
        public void EstrategiaVotosDisponiblesPuntuacionCreator_Crear_DevuelveEstrategiaPuntuacion()
        {
            var creator = new EstrategiaVotosDisponiblesPuntuacionCreator();

            var estrategia = creator.Crear();

            Assert.IsType<EstrategiaVotosDisponiblesPuntuacion>(estrategia);
        }

        [Fact]
        public void EstrategiaVotosDisponiblesBaremadoCreator_Crear_DevuelveEstrategiaBaremado()
        {
            var creator = new EstrategiaVotosDisponiblesBaremadoCreator();

            var estrategia = creator.Crear();

            Assert.IsType<EstrategiaVotosDisponiblesBaremado>(estrategia);
        }
    }
}