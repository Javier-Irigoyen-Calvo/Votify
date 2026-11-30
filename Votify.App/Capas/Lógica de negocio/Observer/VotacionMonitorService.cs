using Microsoft.EntityFrameworkCore;
using Votify.Capas.Persistencia.DB;

namespace Votify.Capas.Lógica_de_negocio.Observer
{
   
    public class VotacionMonitorService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ISujetoVotacion _sujeto;

        
        private readonly HashSet<string> _eventosNotificados = new HashSet<string>();

        public VotacionMonitorService(IServiceProvider serviceProvider, ISujetoVotacion sujeto)
        {
            _serviceProvider = serviceProvider;
            _sujeto = sujeto;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ComprobarVotacionesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[VotacionMonitorService] Error al comprobar votaciones: {ex.Message}");
                }

                
                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
            }
        }

  
       
       
       
        private async Task ComprobarVotacionesAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VotifyDbContext>();

            
            var filtroUtc = DateTime.UtcNow.AddDays(-7);
            var todasVotaciones = await db.SetVotaciones
                .Include(v => v.categoria)
                .Where(v => v.fechaHoraFin >= filtroUtc)
                .AsNoTracking()
                .ToListAsync();

            
            var ahoraUtc = DateTime.UtcNow;
            var en30MinUtc = ahoraUtc.AddMinutes(30);

            foreach (var votacion in todasVotaciones)
            {
                string nombre = votacion.nombre;
                int id = votacion.votacionId;


                var fechaInicio = votacion.fechaHoraInicio.ToUniversalTime();
                var fechaFin = votacion.fechaHoraFin.ToUniversalTime();

                // 30 minutos antes del inicio
                if (fechaInicio > ahoraUtc && fechaInicio <= en30MinUtc)
                {
                    await NotificarSiNoSeHaHechoAsync(id, "30MinAntesInicio", nombre);
                }

                // Inicio de la votación: ya empezó (hace menos de 15 minutos), no ha terminado, no pausada
                if (fechaInicio <= ahoraUtc && fechaInicio >= ahoraUtc.AddMinutes(-15) && fechaFin > ahoraUtc && !votacion.pausada)
                {
                    await NotificarSiNoSeHaHechoAsync(id, "Inicio", nombre);
                }

                // 30 minutos antes del cierre
                if (fechaFin > ahoraUtc && fechaFin <= en30MinUtc)
                {
                    await NotificarSiNoSeHaHechoAsync(id, "30MinAntesCierre", nombre);
                }

                // Cierre de la votación: ya terminó (hace menos de 15 minutos)
                if (fechaFin <= ahoraUtc && fechaFin >= ahoraUtc.AddMinutes(-15))
                {
                    await NotificarSiNoSeHaHechoAsync(id, "Cierre", nombre);
                }

            }
        }


        private async Task NotificarSiNoSeHaHechoAsync(int votacionId, string tipoEvento, string nombreVotacion)
        {
            string clave = $"{votacionId}_{tipoEvento}";

            if (_eventosNotificados.Contains(clave)) return;

            _eventosNotificados.Add(clave);
            await _sujeto.NotificarAsync(votacionId, tipoEvento, nombreVotacion);

            
        }
    }
}
