using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Persistencia.DB;
using Votify.Capas.Presentación.Servicio;

namespace Votify.Capas.Lógica_de_negocio.Observer
{
    public class ObservadorNotificacionVotacion : IObservadorVotacion
    {
        private readonly IServiceProvider _serviceProvider;

        public ObservadorNotificacionVotacion(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task ActualizarAsync(int votacionId, string tipoEvento, string nombreVotacion)
        {
            using var scope = _serviceProvider.CreateScope();
            var servicio = scope.ServiceProvider.GetRequiredService<IServicio>();

            
            string mensaje = GenerarMensaje(tipoEvento, nombreVotacion);
            string tipo = MapearTipoNotificacion(tipoEvento);

           
            await servicio.GenerarNotificacionVotacionAsync(votacionId, tipo, mensaje);

            Console.WriteLine($"[Observer] Notificaciones generadas a través del Servicio para votación '{nombreVotacion}' - Evento: {tipoEvento}");
        }




        private string GenerarMensaje(string tipoEvento, string nombreVotacion)
        {
            return tipoEvento switch
            {
                "30MinAntesInicio" => $"⏰ La votación \"{nombreVotacion}\" comenzará en 30 minutos.",
                "Inicio" => $"🟢 La votación \"{nombreVotacion}\" ha comenzado. ¡Ya puedes votar!",
                "30MinAntesCierre" => $"⚠️ La votación \"{nombreVotacion}\" cerrará en 30 minutos. ¡No olvides votar!",
                "Cierre" => $"🔴 La votación \"{nombreVotacion}\" ha cerrado.",
                "Pausada" => $"⏸️ La votación \"{nombreVotacion}\" ha sido pausada temporalmente.",
                "Reanudada" => $"▶️ La votación \"{nombreVotacion}\" ha sido reanudada.",
                "VotosEliminados" => $"⚠️ Se ha cambiado el tipo de votación en \"{nombreVotacion}\". Los votos emitidos anteriormente han sido eliminados.",
                "ConfiguracionCambiada" => $"⚙️ Se han actualizado los ajustes de la votación \"{nombreVotacion}\".",
                _ => $"📢 Actualización sobre la votación \"{nombreVotacion}\"."
            };
        }
        private string MapearTipoNotificacion(string tipoEvento)
        {
            return tipoEvento switch
            {
                "30MinAntesInicio" => "info",
                "Inicio" => "inicio",
                "30MinAntesCierre" => "cierre",
                "Cierre" => "fin",
                "Pausada" => "pausada",
                "Reanudada" => "reanudada",
                "VotosEliminados" => "alertaVotosEliminados",
                "ConfiguracionCambiada" => "actualizacionVotacion",
                _ => "actualizacion"
            };
        }
    }
}
