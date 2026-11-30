using Xunit;
using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Lógica_de_negocio.Factory;
using Votify.Capas.Lógica_de_negocio.Strategy;

namespace Pruebas
{
    // =========================================================================
    // TESTS: EventoPredCreator
    // =========================================================================

    public class EventoPredCreatorTests
    {
        private readonly EventoPredCreator _creator = new EventoPredCreator();

        [Fact]
        public void Crear_ConSoloNombre_RetornaEventoPredConNombreCorrecto()
        {
            // Arrange
            string nombre = "Hackathon 2025";

            // Act
            Evento evento = _creator.Crear(nombre);

            // Assert
            Assert.NotNull(evento);
            Assert.IsType<EventoPred>(evento);
            Assert.Equal(nombre, ((EventoPred)evento).nombre);
        }

        [Fact]
        public void Crear_ConSoloNombre_RetornaInstanciaDeEventoPred()
        {
            // Act
            Evento evento = _creator.Crear("Test");

            // Assert
            Assert.IsType<EventoPred>(evento);
        }

        [Fact]
        public void Crear_ConTodosLosParametros_RetornaEventoPredConDatosCorrectos()
        {
            // Arrange
            string nombre = "Concurso de Proyectos";
            string descripcion = "Evento para premiar los mejores proyectos tecnológicos";
            DateTime fechaInicio = new DateTime(2025, 6, 1, 9, 0, 0);
            DateTime fechaFin = new DateTime(2025, 6, 2, 18, 0, 0);
            int maxParticipantes = 50;
            string contraAdmin = "admin123";
            string contraJurado = "jurado456";

            // Act
            Evento evento = _creator.Crear(nombre, descripcion, fechaInicio, fechaFin, maxParticipantes, contraAdmin, contraJurado);
            var eventoPred = evento as EventoPred;

            // Assert
            Assert.NotNull(eventoPred);
            Assert.Equal(nombre, eventoPred.nombre);
            Assert.Equal(descripcion, eventoPred.descripcion);
            Assert.Equal(fechaInicio, eventoPred.fechaHoraInicio);
            Assert.Equal(fechaFin, eventoPred.fechaHoraFin);
            Assert.Equal(maxParticipantes, eventoPred.maxParticipantes);
            Assert.Equal(contraAdmin, eventoPred.contraAdmin);
            Assert.Equal(contraJurado, eventoPred.contraJurado);
        }

        [Fact]
        public void Crear_ConTodosLosParametros_RetornaInstanciaDeEventoPred()
        {
            // Act
            Evento evento = _creator.Crear("Test", "Descripción", DateTime.Now, DateTime.Now.AddHours(1), 10, "a", "b");

            // Assert
            Assert.IsType<EventoPred>(evento);
        }

        [Fact]
        public void Crear_ConSoloNombre_ModalidadEsPredeterminado()
        {
            // Act
            Evento evento = _creator.Crear("Test");

            // Assert
            Assert.Equal("Predeterminado", evento.ModalidadEvento());
        }

        [Fact]
        public void Crear_ConTodosLosParametros_ListaCategoriasInicializada()
        {
            // Act
            var evento = _creator.Crear("Test", "Descripción", DateTime.Now, DateTime.Now.AddHours(1), 10, "a", "b") as EventoPred;

            // Assert
            Assert.NotNull(evento!.Categorias);
            Assert.Empty(evento.Categorias);
        }

        [Fact]
        public void Crear_ConSoloNombre_ListaCategoriasInicializada()
        {
            // Act
            var evento = _creator.Crear("Test") as EventoPred;

            // Assert
            Assert.NotNull(evento!.Categorias);
            Assert.Empty(evento.Categorias);
        }
    }

    // =========================================================================
    // TESTS DE INTEGRACIÓN: Verifican la herencia y polimorfismo del patrón
    // =========================================================================

    public class PruebasFabrica
    {
        [Fact]
        public void EventoPredCreator_EsSubtipoDeEventoCreator()
        {
            // Assert
            Assert.True(typeof(EventoPredCreator).IsSubclassOf(typeof(EventoCreator)));
        }

        [Fact]
        public void EstrategiaVotoSimpleCreator_EsSubtipoDeEstrategiaVotoCreator()
        {
            // Assert
            Assert.True(typeof(EstrategiaVotoSimpleCreator).IsSubclassOf(typeof(EstrategiaVotoCreator)));
        }

        [Fact]
        public void EstrategiaVotoBaremadoCreator_EsSubtipoDeEstrategiaVotoCreator()
        {
            // Assert
            Assert.True(typeof(EstrategiaVotoBaremadoCreator).IsSubclassOf(typeof(EstrategiaVotoCreator)));
        }

        [Fact]
        public void EstrategiaVotoPuntuacionCreator_EsSubtipoDeEstrategiaVotoCreator()
        {
            // Assert
            Assert.True(typeof(EstrategiaVotoPuntuacionCreator).IsSubclassOf(typeof(EstrategiaVotoCreator)));
        }

        [Fact]
        public void EventoPredCreator_ProductoEsSubtipoDeEvento()
        {
            // Arrange
            EventoCreator creator = new EventoPredCreator();

            // Act
            Evento evento = creator.Crear("Test");

            // Assert
            Assert.IsAssignableFrom<Evento>(evento);
        }

        [Fact]
        public void EventoPredCreator_ConParametros_ProductoImplementaModalidadEvento()
        {
            // Arrange
            EventoCreator creator = new EventoPredCreator();

            // Act
            Evento evento = creator.Crear("Test", "Descripción", DateTime.Now, DateTime.Now.AddHours(1), 10, "a", "b");

            // Assert — polimorfismo: se puede llamar al método abstracto a través del tipo base
            Assert.NotNull(evento.ModalidadEvento());
            Assert.NotEmpty(evento.ModalidadEvento());
        }
    }
}