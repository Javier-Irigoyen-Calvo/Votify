using Votify.Capas.Lógica_de_negocio.Factory;
using Votify.Capas.Lógica_de_negocio.Strategy;
using Xunit;

namespace Pruebas
{
    public class PruebasCreadoresEstrategia
    {
        [Fact]
        public void EstrategiaVotoSimpleCreator_CreaInstanciaCorrecta()
        {
            // Arrange
            var creator = new EstrategiaVotoSimpleCreator();

            // Act
            var estrategia = creator.Crear();

            // Assert
            Assert.IsType<EstrategiaVotoSimple>(estrategia);
            Assert.Equal("Voto Simple", estrategia.Nombre);
        }

        [Fact]
        public void EstrategiaVotoPuntuacionCreator_CreaInstanciaCorrecta()
        {
            // Arrange
            var creator = new EstrategiaVotoPuntuacionCreator();

            // Act
            var estrategia = creator.Crear();

            // Assert
            Assert.IsType<EstrategiaVotoPuntuacion>(estrategia);
            Assert.Equal("Voto por Puntuación", estrategia.Nombre);
        }

        [Fact]
        public void EstrategiaVotoBaremadoCreator_CreaInstanciaCorrecta()
        {
            // Arrange
            var creator = new EstrategiaVotoBaremadoCreator();

            // Act
            var estrategia = creator.Crear();

            // Assert
            Assert.IsType<EstrategiaVotoBaremado>(estrategia);
            Assert.Equal("Voto Baremado", estrategia.Nombre);
        }
    }
}
