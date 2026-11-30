using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Threading.Tasks;
using Votify.Capas.Lógica_de_negocio.Builder;
using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Lógica_de_negocio.Observer;
using Votify.Capas.Persistencia.DB;
using Votify.Capas.Presentación.Servicio;

namespace Votify.Capas.Presentación.Observer
{
    public class ObservadorCertificados : IObservadorEvento
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IGeneradorCertificadoPdf _generadorPdf;

        public ObservadorCertificados(IServiceScopeFactory scopeFactory, IGeneradorCertificadoPdf generadorPdf)
        {
            _scopeFactory = scopeFactory;
            _generadorPdf = generadorPdf;
        }

        public async Task ActualizarAsync(int eventoId, string tipoEvento = "", string mensaje = "")
        {
            if (tipoEvento != "Fin Evento") return;

            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<VotifyDbContext>();

            var evento = await dbContext.SetEventos.FirstOrDefaultAsync(e => e.eventoId == eventoId);
            if (evento == null) return;

            var inscripciones = await dbContext.SetInscripciones
                .Include(i => i.usuario)
                .Where(i => i.eventoId == eventoId && i.usuario != null && i.rol == Rol.Participante)
                .ToListAsync();

            var premios = await dbContext.SetPremios
                .Include(p => p.votacion)
                    .ThenInclude(v => v.categoria)
                .Include(p => p.ganador)
                .Where(p => p.votacion != null
                         && p.votacion.categoria != null
                         && p.votacion.categoria.eventoId == eventoId
                         && p.ganador != null) 
                .ToListAsync();

            var proyectos = await dbContext.SetProyectos
                .Where(p => p.eventoId == eventoId)
                .ToListAsync();

            var votacionIds = premios
                .Select(p => p.votacion.votacionId)
                .Distinct()
                .ToList();

            var todoLosVotos = await dbContext.SetVotos
                .Include(v => v.proyecto)
                .Include(v => v.votacion)
                .Where(v => votacionIds.Contains(v.votacion.votacionId))
                .ToListAsync();

            var rankingPorVotacion = votacionIds.ToDictionary(
            votacionId => votacionId,
            votacionId =>
            {
                // Verificar si el Jurado guardó un ranking manual para esta votación
                var rankingManual = dbContext.SetRankingsManuales
                    .Where(rm => rm.votacionId == votacionId)
                    .OrderBy(rm => rm.posicion)
                    .Select(rm => rm.proyectoId)
                    .ToList();

                if (rankingManual.Any())
                {
                    // Si existe, devuelveel ranking manual
                    return rankingManual;
                }

                // Si no hay ranking manual, usamos los votos matemáticos
                var votacion = premios.First(p => p.votacion.votacionId == votacionId).votacion;
                var votosVotacion = todoLosVotos.Where(v => v.votacion.votacionId == votacionId).ToList();

                return votosVotacion
                    .GroupBy(v => v.proyecto.proyectoId)
                    .Select(g => new
                    {
                        ProyectoId = g.Key,
                        Puntuacion = votacion.modoVotacion == 2
                            ? g.Average(v => v.puntuacionFinal)
                            : g.Sum(v => v.puntuacionFinal)
                    })
                    .OrderByDescending(x => x.Puntuacion)
                    .Select(x => x.ProyectoId)
                    .ToList();
            });

            var premiosConPosicion = premios
                .Select(p =>
                {
                    var ranking = rankingPorVotacion.GetValueOrDefault(p.votacion.votacionId);
                    var proyectoGanador = proyectos.FirstOrDefault(pr => pr.usuarioId == p.ganador.usuarioId);
                    int posicion = 0;
                    if (ranking != null && proyectoGanador != null)
                    {
                        var idx = ranking.IndexOf(proyectoGanador.proyectoId);
                        posicion = idx >= 0 ? idx + 1 : 0;
                    }
                    return (Premio: p, Posicion: posicion);
                })
                .Where(x => x.Posicion > 0)
                .ToList();

            var usuariosConCertificado = await dbContext.SetCertificados
                .Where(c => c.EventoId == eventoId)
                .Select(c => c.UsuarioId)
                .ToHashSetAsync();

            var director = new DirectorCertificados();
            var eventoConNombre = await dbContext.SetEventos
                .OfType<EventoPred>()
                .FirstOrDefaultAsync(e => e.eventoId == eventoId) ?? evento;

            await using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                foreach (var inscripcion in inscripciones)
                {
                    if (usuariosConCertificado.Contains(inscripcion.usuarioId)) continue;

                    var premiosGanados = premiosConPosicion
                        .Where(x => x.Premio.ganador?.usuarioId == inscripcion.usuarioId)
                        .Select(x => (x.Premio, x.Posicion))
                        .ToList();

                    ICertificadoBuilder builder = premiosGanados.Any()
                        ? new CertificadoPremioBuilder()
                        : new CertificadoParticipacionBuilder();

                    var proyectoUsuario = proyectos.FirstOrDefault(p => p.usuarioId == inscripcion.usuarioId);
                    var certificado = director.Construir(
                        builder,
                        inscripcion.usuario,
                        eventoConNombre,
                        premiosGanados,
                        proyectoUsuario?.titulo);

                    var pdfBytes = await _generadorPdf.GenerarAsync(certificado);
                    certificado.ArchivoPdf = pdfBytes;
                    dbContext.SetCertificados.Add(certificado);
                }

                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.Error.WriteLine(
                    $"[ObservadorCertificados] Error generando certificados para evento {eventoId}: {ex.Message}");
                throw;
            }
        }
    }
}