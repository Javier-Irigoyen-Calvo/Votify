using Votify.Capas.Lógica_de_negocio.Observer;
using Xunit;

namespace Pruebas
{
    public class PruebasObserver
    {
        [Fact]
        public async Task SujetoVotacion_SuscribirMismoObservadorDosVeces_NotificaSoloUnaVez()
        {
            var sujeto = new SujetoVotacion();
            var observador = new ObservadorVotacionFake();

            sujeto.Suscribir(observador);
            sujeto.Suscribir(observador);
            await sujeto.NotificarAsync(5, "cerrada", "Final");

            Assert.Single(observador.Notificaciones);
            Assert.Equal((5, "cerrada", "Final"), observador.Notificaciones[0]);
        }

        [Fact]
        public async Task SujetoVotacion_DesuscribirObservador_NoRecibeNuevasNotificaciones()
        {
            var sujeto = new SujetoVotacion();
            var observador = new ObservadorVotacionFake();

            sujeto.Suscribir(observador);
            sujeto.Desuscribir(observador);
            await sujeto.NotificarAsync(9, "abierta", "Semifinal");

            Assert.Empty(observador.Notificaciones);
        }

        [Fact]
        public async Task SujetoEvento_NotificarAsync_EnviaDatosATodosLosObservadores()
        {
            var sujeto = new SujetoEvento();
            var primerObservador = new ObservadorEventoFake();
            var segundoObservador = new ObservadorEventoFake();

            sujeto.Suscribir(primerObservador);
            sujeto.Suscribir(segundoObservador);
            await sujeto.NotificarAsync(3, "finalizado", "Evento finalizado");

            Assert.Equal((3, "finalizado", "Evento finalizado"), primerObservador.Notificaciones.Single());
            Assert.Equal((3, "finalizado", "Evento finalizado"), segundoObservador.Notificaciones.Single());
        }

        [Fact]
        public async Task SujetoPresentacion_NotificarAsync_PropagaTipoEventoYParametro()
        {
            var sujeto = new SujetoPresentacion();
            var observador = new ObservadorPresentacionFake();

            sujeto.Suscribir(observador);
            await sujeto.NotificarAsync("categoria-seleccionada", 12);

            Assert.Equal(("categoria-seleccionada", 12), observador.Notificaciones.Single());
        }

        private sealed class ObservadorVotacionFake : IObservadorVotacion
        {
            public List<(int VotacionId, string TipoEvento, string NombreVotacion)> Notificaciones { get; } = new();

            public Task ActualizarAsync(int votacionId, string tipoEvento, string nombreVotacion)
            {
                Notificaciones.Add((votacionId, tipoEvento, nombreVotacion));
                return Task.CompletedTask;
            }
        }

        private sealed class ObservadorEventoFake : IObservadorEvento
        {
            public List<(int EventoId, string TipoEvento, string Mensaje)> Notificaciones { get; } = new();

            public Task ActualizarAsync(int eventoId, string tipoEvento = "", string mensaje = "")
            {
                Notificaciones.Add((eventoId, tipoEvento, mensaje));
                return Task.CompletedTask;
            }
        }

        private sealed class ObservadorPresentacionFake : IObservadorPresentacion
        {
            public List<(string TipoEvento, int? Parametro)> Notificaciones { get; } = new();

            public Task ActualizarAsync(string tipoEvento, int? parametro)
            {
                Notificaciones.Add((tipoEvento, parametro));
                return Task.CompletedTask;
            }
        }
    }
}