using Votify.Capas.Lógica_de_negocio.Factory;
using Votify.Capas.Lógica_de_negocio.Strategy;
using Xunit;

namespace Pruebas
{
    public class PruebasCreadoresEstrategiasDashboard
    {
        [Fact]
        public void EstrategiaDashboardSimpleCreator_CreaInstanciaCorrecta()
        {
            // Arrange
            var creator = new EstrategiaDashboardSimpleCreator();

            // Act
            var estrategia = creator.Crear();

            // Assert
            Assert.IsType<EstrategiaDashboardSimple>(estrategia);
        }

        [Fact]
        public void EstrategiaDashboardPuntuacionCreator_CreaInstanciaCorrecta()
        {
            // Arrange
            var creator = new EstrategiaDashboardPuntuacionCreator();

            // Act
            var estrategia = creator.Crear();

            // Assert
            Assert.IsType<EstrategiaDashboardPuntuacion>(estrategia);
        }

        [Fact]
        public void EstrategiaDashboardBaremadoCreator_CreaInstanciaCorrecta()
        {
            // Arrange
            var creator = new EstrategiaDashboardBaremadoCreator();

            // Act
            var estrategia = creator.Crear();

            // Assert
            Assert.IsType<EstrategiaDashboardBaremado>(estrategia);
        }
    }
}