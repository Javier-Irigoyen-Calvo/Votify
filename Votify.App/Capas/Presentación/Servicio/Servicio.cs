using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Supabase;
using Supabase.Interfaces;
using Supabase.Storage;
using System.IO;
using System.Numerics;
using System.Reactive.Concurrency;
using System.Security.Cryptography.Xml;
using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Lógica_de_negocio.Factory;
using Votify.Capas.Lógica_de_negocio.Observer;
using Votify.Capas.Lógica_de_negocio.Proxy;
using Votify.Capas.Lógica_de_negocio.Strategy;
using Votify.Capas.Persistencia.DB;
using Votify.Capas.Persistencia.Interfaces;
using Votify.Capas.Presentación.DTO;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Votify.Capas.Presentación.ConfiguracionVotacion;

namespace Votify.Capas.Presentación.Servicio
{
    public class Servicio : IServicio
    {
        public static IServiceProvider ServiceProvider { get; set; }
        private readonly IUnitOfWork _uow;
        private readonly IGestionArchivos _gestionArchivos;
        private readonly ISujetoVotacion _sujetoVotacion;
        private readonly ISujetoEvento _sujetoEvento;
        private readonly ISujetoPresentacion _sujetoPresentacion;
        private readonly ProtectedSessionStorage _protectedSessionStorage;
        private IRepositorio<Premio> _premioRepositorio;

        public Servicio(IUnitOfWork uow, IGestionArchivos gestionArchivos, IRepositorio<Evento> repEventos, IRepositorio<Proyecto> repProyectos, IRepositorio<Categoria> repCategorias, IRepositorio<Usuario> repUsuarios, IRepositorio<Votacion> repVotacion, IRepositorio<Voto> repVotos, IRepositorio<Inscripcion> repInscripciones, IRepositorio<Notificacion> repNotificaciones, IRepositorio<Premio> repPremios, IRepositorio<RankingManual> repRankingsManuales, ISujetoVotacion sujetoVotacion, ISujetoEvento sujetoEvento, ISujetoPresentacion sujetoPresentacion, ProtectedSessionStorage protectedSessionStorage)
        {
            _uow = uow;
            _gestionArchivos = gestionArchivos;
            _eventoRepositorio = repEventos;
            _proyectoRepositorio = repProyectos;
            _categoriaRepositorio = repCategorias;
            _usuarioRepositorio = repUsuarios;
            _votacionRepositorio = repVotacion;
            _votoRepositorio = repVotos;
            _inscripcionRepositorio = repInscripciones;
            _notificacionRepositorio = repNotificaciones;
            _rankingManualRepositorio = repRankingsManuales;
            _premioRepositorio = repPremios;
            _sujetoVotacion = sujetoVotacion;
            _sujetoEvento = sujetoEvento;
            _sujetoPresentacion = sujetoPresentacion;
            _protectedSessionStorage = protectedSessionStorage;
        }

        #region Repositorios
        private IRepositorio<Evento> _eventoRepositorio;
        private IRepositorio<Proyecto> _proyectoRepositorio;
        private IRepositorio<Categoria> _categoriaRepositorio;
        private IRepositorio<Usuario> _usuarioRepositorio;
        private IRepositorio<Votacion> _votacionRepositorio;
        private IRepositorio<Voto> _votoRepositorio;
        private IRepositorio<Inscripcion> _inscripcionRepositorio;
        private IRepositorio<Notificacion> _notificacionRepositorio;
        private IRepositorio<RankingManual> _rankingManualRepositorio;
        #endregion

        #region Login
        private Usuario _usuarioLogueado;
        public async Task<int> LoginAsync(string email, string password)
        {
            var usuario = _usuarioRepositorio.AsQueryable().AsNoTracking().FirstOrDefault(u => u.email == email && u.contrasenya == password);
            if (usuario == null)
            {
                throw new UnauthorizedAccessException("Credenciales inválidas");
            }
            _usuarioLogueado = usuario; // Guardar el usuario logueado
            try
            {
                await _protectedSessionStorage.SetAsync("userId", usuario.usuarioId);
            }
            catch { } // Ignorar errores de JS Interop en pre-render
            Console.WriteLine($"Usuario logueado: {usuario.nombre} (ID: {usuario.usuarioId})");
            return usuario.usuarioId;
        }
        #endregion

        #region Logout
        public async Task LogoutAsync()
        {
            _usuarioLogueado = null; // Limpiar el usuario logueado
            try
            {
                await _protectedSessionStorage.DeleteAsync("userId");
            }
            catch { }
            Console.WriteLine("Logout exitoso.");
        }
        #endregion

        #region Signin

        public async Task<int> SigninAsync(UsuarioDTO usuario)
        {
            var nuevoUsuario = new Usuario(usuario.nombre, usuario.email, usuario.contrasenya)
            {
                urlImagenPerfil = usuario.urlImagenPerfil,
                nombreUnicoImagenPerfil = usuario.nombreUnicoImagenPerfil
            };

            await _usuarioRepositorio.AddAsync(nuevoUsuario);
            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("UsuarioCreado", nuevoUsuario.usuarioId);

            return nuevoUsuario.usuarioId;
        }

        #endregion

        #region Creación y finalización de eventos
        public enum TipoEvento
        {
            Predeterminado = 1,
        }
        public async Task<int> CrearEventoAsync(EventoDTO dto, int opcion)
        {
            EventoCreator eventoCreator; // Si lo dejamos fuera, queda más limpio, así el switch solo crea el creator específico

            switch (opcion)
            {
                case (int)TipoEvento.Predeterminado:
                    eventoCreator = new EventoPredCreator();
                    break;
                default:
                    throw new ArgumentException("Opción no válida");
            }

            Evento evento = eventoCreator.Crear(dto.nombre, dto.descripcion, NormalizarFechaUtc(dto.fechaHoraInicio), NormalizarFechaUtc(dto.fechaHoraFin), dto.maxParticipantes, dto.contraAdmin, dto.contraJurado);

            await _eventoRepositorio.AddAsync(evento);
            Categoria inicial = new Categoria("General", "En esta categoría se evaluarán los aspectos generales de los proyectos.", evento);
            await _categoriaRepositorio.AddAsync(inicial);
            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("EventoCreado", null);

            return evento.eventoId;
        }

        public async Task ActualizarEventoAsync(EventoDTO dto)
        {
            var evento = await _eventoRepositorio.GetByIdAsync(dto.eventoId);
            if (evento == null) throw new Exception("Evento no encontrado");

            evento.nombre = dto.nombre;
            evento.descripcion = dto.descripcion;
            evento.fechaHoraInicio = NormalizarFechaUtc(dto.fechaHoraInicio);
            evento.fechaHoraFin = NormalizarFechaUtc(dto.fechaHoraFin);
            evento.maxParticipantes = dto.maxParticipantes;
            evento.notificaciones = dto.notificaciones;

            await _eventoRepositorio.UpdateAsync(evento);
            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("EventoActualizado", evento.eventoId);
            await _sujetoEvento.NotificarAsync(evento.eventoId, "ConfiguracionCambiada", "");
        }

        public async Task EliminarEventoAsync(int eventoId)
        {
            var evento = await _eventoRepositorio.GetByIdAsync(eventoId);
            if (evento == null) throw new KeyNotFoundException($"El evento con ID {eventoId} no existe.");

            if (evento.fechaHoraInicio <= DateTime.UtcNow)
                throw new InvalidOperationException("No se puede eliminar un evento que ya ha comenzado.");

            await _eventoRepositorio.DeleteAsync(eventoId);
            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("EventoActualizado", eventoId);
            await _sujetoEvento.NotificarAsync(eventoId, "EventoEliminado", "");
        }

        public async Task FinalizarEventoAsync(int eventoId)
        {
            var evento = await _eventoRepositorio.AsQueryable()
                            .Include(e => e.Categorias)
                            .FirstOrDefaultAsync(e => e.eventoId == eventoId);
            if (evento == null) throw new InvalidOperationException("El evento no existe.");

            // Repartir premios por cada votación de cada categoría
            if (evento.Categorias != null)
            {
                foreach (var categoria in evento.Categorias)
                {
                    var votaciones = await _votacionRepositorio.AsQueryable()
                        .Where(v => v.categoria.categoriaId == categoria.categoriaId)
                        .ToListAsync();

                    foreach (var votacion in votaciones)
                    {
                        var premios = await _premioRepositorio.AsQueryable()
                            .Include(p => p.ganador)
                            .Where(p => p.votacion.votacionId == votacion.votacionId)
                            .OrderBy(p => p.premioId)
                            .ToListAsync();

                        if (!premios.Any()) continue;

                        var ranking = await ObtenerRankingPorVotacionAsync(votacion.votacionId);

                        for (int i = 0; i < Math.Min(premios.Count, ranking.Count); i++)
                        {
                            var proyectoGanador = ranking[i].Proyecto;
                            var usuarioGanador = await _usuarioRepositorio.GetByIdAsync(proyectoGanador.usuarioId);
                            premios[i].ganador = usuarioGanador;
                        }
                    }
                }

                await _uow.SaveChangesAsync();

                await _sujetoEvento.NotificarAsync(evento.eventoId, "Fin Evento");
            }
            evento.estadoFinalizado = true;
            await _uow.SaveChangesAsync();

            using var scope = ServiceProvider.CreateScope();
            await _sujetoEvento.NotificarAsync(evento.eventoId, "Fin Evento");
        }

        #endregion

        #region Certificados
        public async Task<List<CertificadoDTO>> ObtenerCertificadosPorUsuarioAsync(int usuarioId)
        {
            using var scope = ServiceProvider.CreateScope();
            var db = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<VotifyDbContext>(scope.ServiceProvider);

            var certificados = await db.SetCertificados
                .Include(c => c.Evento)
                .Include(c => c.Premio)
                .Where(c => c.UsuarioId == usuarioId)
                .OrderByDescending(c => c.FechaEmision)
                .ToListAsync();

            return certificados.Select(c =>
            {
                var dto = c.MapearACertificadoDTO();
                if (c.Evento != null)
                {
                    dto.FechaInicio = c.Evento.fechaHoraInicio;
                    dto.FechaFin = c.Evento.fechaHoraFin;
                }
                return dto;
            }).ToList();
        }
        #endregion

        #region Creación de proyectos
        public enum TipoProyecto
        {
            Predeterminado = 1,
        }

        public async Task<List<VotacionDTO>> ObtenerVotacionesPorEventoAsync(int eventoId)
        {
            var votaciones = await _votacionRepositorio.AsQueryable()
             .Include(v => v.categoria)
                .Include(v => v.Premios)
                .Where(v => v.categoria.evento.eventoId == eventoId)
                .AsNoTracking()
                .ToListAsync();

            return votaciones.Select(v => new VotacionDTO
            {
                votacionId = v.votacionId,
                nombre = v.nombre,
                categoria = v.categoria == null ? null : v.categoria.MapearACategoriaDTO(),
                modoVotacion = v.modoVotacion,
                tipoJurado = v.tipoJurado,
                votosTotales = v.votosTotales,
                comentarios = v.comentarios,
                comentariosObligatorios = v.comentariosObligatorios,
                votosAnonimos = v.votosAnonimos,
                autovoto = v.autovoto,
                plantillaBaremosAsignada = v.plantillaBaremosAsignada,
                Premios = v.Premios?.Select(p => p.MapearAPremioDTO()).ToList() ?? new List<PremioDTO>(),
                fechaHoraInicio = v.fechaHoraInicio,
                fechaHoraFin = v.fechaHoraFin,
                pausada = v.pausada,
                puntosMaximos = v.puntosMaximos
            }).ToList();
        }

        public async Task<int> CrearProyectoAsync(ProyectoDTO dto, int eventoId, Stream archivoStream, string nombreArchivo)
        {
            Evento eventoExistente = await _eventoRepositorio.GetByIdAsync(eventoId);
            if (eventoExistente == null) throw new Exception($"El evento con ID {eventoId} no existe.");
            if (DateTime.UtcNow > eventoExistente.fechaHoraInicio)
            {
                throw new InvalidOperationException("No se pueden registrar proyectos una vez ha comenzado el evento.");
            }

            var idsCategorias = dto.Categorias.Select(c => c.categoriaId).ToList();
            var categoriasDominio = await _categoriaRepositorio.AsQueryable()
                .Where(c => idsCategorias.Contains(c.categoriaId))
                .ToListAsync();

            var (urlPortada, nombreUnicoPortada, tamanoBytesPortada) = await _gestionArchivos.SubirArchivoAsync(archivoStream, nombreArchivo, "imagenes-portada-proyectos");

            Proyecto proyecto = new Proyecto(dto.Titulo, dto.Descripcion, categoriasDominio, eventoId);

            proyecto.urlPortada = urlPortada;
            proyecto.nombreUnicoPortada = nombreUnicoPortada;

            proyecto.evento = eventoExistente;
            proyecto.Categorias = categoriasDominio;
            proyecto.usuarioId = _usuarioLogueado.usuarioId;

            await _proyectoRepositorio.AddAsync(proyecto);
            await _uow.SaveChangesAsync();

            foreach (var categoria in categoriasDominio)
            {
                // Contar el total de proyectos en esta categoría TRAS guardar el nuevo
                int totalProyectosEnCategoria = await _proyectoRepositorio.AsQueryable()
                    .CountAsync(p => p.Categorias.Any(c => c.categoriaId == categoria.categoriaId));

                // Obtener todas las votaciones de esta categoría que sean baremadas (2) o de puntuación (1)
                var votacionesAfectadas = await _votacionRepositorio.AsQueryable()
                    .Where(v => v.categoria.categoriaId == categoria.categoriaId &&
                                (v.modoVotacion == 2 || v.modoVotacion == 1))
                    .ToListAsync();

                foreach (var votacion in votacionesAfectadas)
                {
                    votacion.votosTotales = totalProyectosEnCategoria;
                }
            }

            await _uow.SaveChangesAsync();

            await _sujetoEvento.NotificarAsync(eventoId, "NuevoProyecto", dto.Titulo);
            await _sujetoPresentacion.NotificarAsync("NuevoProyecto", eventoId);

            return proyecto.proyectoId;
        }
        #endregion

        #region Creación de categorías
        public async Task<List<EventoDTO>> ObtenerEventosAsync()
        {
            var entities = await _eventoRepositorio.AsQueryable()
                                                    .AsNoTracking() // No guarda estado (ahorra RAM)
                                                    .ToListAsync();

            return entities.Select(e => e.MapearAEventoDTO()).ToList();
        }
        public async Task<int> CrearCategoriaAsync(CategoriaDTO dto, int eventoId)
        {
            Evento evento = await _eventoRepositorio.GetByIdAsync(eventoId);
            if (evento == null)
            {
                throw new Exception("Evento no encontrado");
            }

            Categoria categoria = new Categoria
            {
                nombre = dto.nombre,
                descripcion = dto.descripcion,
                evento = evento
            };

            await _categoriaRepositorio.AddAsync(categoria);
            await _uow.SaveChangesAsync();

            await _sujetoEvento.NotificarAsync(eventoId, "NuevaCategoria", dto.nombre);

            return categoria.categoriaId;
        }

        public async Task ActualizarCategoriaAsync(CategoriaDTO dto)
        {
            var categoria = await _categoriaRepositorio.GetByIdAsync(dto.categoriaId);
            if (categoria == null) throw new Exception("Categoría no encontrada");

            categoria.nombre = dto.nombre;
            categoria.descripcion = dto.descripcion;

            await _categoriaRepositorio.UpdateAsync(categoria);
            await _uow.SaveChangesAsync();

            await _sujetoEvento.NotificarAsync(categoria.evento.eventoId, "CategoriaActualizada", dto.nombre);
        }

        public async Task EliminarCategoriaAsync(int categoriaId)
        {
            var categoria = await _categoriaRepositorio.GetByIdAsync(categoriaId);
            if (categoria == null) throw new Exception("Categoría no encontrada");

            if (categoria.nombre == "General")
                throw new Exception("La categoría 'General' no se puede eliminar.");

            var votaciones = await _votacionRepositorio.GetAllAsync();
            var votacionesCategoria = votaciones.Where(v => v.categoria != null && v.categoria.categoriaId == categoriaId).ToList();
            foreach (var votacion in votacionesCategoria)
            {
                var votos = await _votoRepositorio.GetAllAsync();
                var votosVotacion = votos.Where(v => v.votacion != null && v.votacion.votacionId == votacion.votacionId).ToList();
                foreach (var voto in votosVotacion)
                {
                    await _votoRepositorio.DeleteAsync(voto.votoId);
                }
                await _votacionRepositorio.DeleteAsync(votacion.votacionId);
            }

            var proyectos = await _proyectoRepositorio.GetAllAsync();
            var proyectosCategoria = proyectos.Where(p => p.Categorias != null && p.Categorias.Any(c => c.categoriaId == categoriaId)).ToList();
            foreach (var proyecto in proyectosCategoria)
            {
                var catToRemove = proyecto.Categorias.FirstOrDefault(c => c.categoriaId == categoriaId);
                if (catToRemove != null)
                {
                    proyecto.Categorias.Remove(catToRemove);
                    await _proyectoRepositorio.UpdateAsync(proyecto);
                }
            }

            await _categoriaRepositorio.DeleteAsync(categoriaId);
            await _uow.SaveChangesAsync();

            await _sujetoEvento.NotificarAsync(categoria.evento.eventoId, "CategoriaEliminada", categoria.nombre);
        }
        #endregion

        #region Asignación tipo de baremos 
        public enum TipoPlantillaBaremo
        {
            Ninguno = 0,
            Hackathon = 1,
            Cientifico = 2
        }
        public async Task<int> AsignarBaremoAEventoAsync(int eventoId, int tipoBaremo)
        {
            Evento evento = await _eventoRepositorio.GetByIdAsync(eventoId);

            if (evento == null)
            {
                throw new KeyNotFoundException($"El evento con ID {eventoId} no existe.");
            }

            if (!Enum.IsDefined(typeof(TipoPlantillaBaremo), tipoBaremo))
            {
                throw new ArgumentException("Opción de baremo no válida", nameof(tipoBaremo));
            }

            evento.PlantillaBaremoAsignada = tipoBaremo;

            //await _eventoRepositorioPred.UpdateAsync(evento);
            await _uow.SaveChangesAsync();

            return tipoBaremo;
        }
        #endregion

        #region Votaciones
        public async Task<int> EmitirVotoAsync(SolicitudVotoDTO solicitud)
        {
            Proyecto proyectoEntidad = await _proyectoRepositorio.GetByIdAsync(solicitud.Proyecto.proyectoId);
            if (proyectoEntidad == null) throw new KeyNotFoundException($"El proyecto con ID {solicitud.Proyecto.proyectoId} no existe.");
            Evento evento = await _eventoRepositorio.GetByIdAsync(proyectoEntidad.eventoId);
            if (evento == null) throw new KeyNotFoundException($"El evento con ID {proyectoEntidad.eventoId} no existe.");

            Usuario votanteEntidad = await _usuarioRepositorio.GetByIdAsync(solicitud.Votante.usuarioId);
            if (votanteEntidad == null) throw new KeyNotFoundException($"El usuario con ID {solicitud.Votante.usuarioId} no existe.");

            if (solicitud.Inscripcion == null) throw new ArgumentException("Se requiere información de inscripción para emitir un voto.");

            if (solicitud.Votacion == null) throw new Exception("Debe seleccionar una votación.");
            Votacion votacionEntidad = await _votacionRepositorio.GetByIdAsync(solicitud.Votacion.votacionId);
            if (votacionEntidad == null) throw new KeyNotFoundException($"La votación con ID {solicitud.Votacion.votacionId} no existe.");

            Inscripcion inscripcionEntidad = await _inscripcionRepositorio.GetByIdAsync(solicitud.Inscripcion.inscripcionId);
            if (inscripcionEntidad == null) throw new KeyNotFoundException($"La inscripción con ID {solicitud.Inscripcion.inscripcionId} no existe.");

            // Usamos el patrón Estrategia para manejar la lógica de votación
            EstrategiaVotoCreator creator = votacionEntidad.modoVotacion switch
            {
                0 => new EstrategiaVotoSimpleCreator(),
                1 => new EstrategiaVotoPuntuacionCreator(),
                2 => new EstrategiaVotoBaremadoCreator(),
                _ => throw new ArgumentException("Modo de votación no reconocido.")
            };
            var estrategia = creator.Crear();

            var dimensionesValorDomain = solicitud.DimensionesValor?.Select(d => new DimensionValor(d.nombre, d.peso, d.valor, d.comentarioDimensionValor)).ToList();
            Voto voto = new Voto(proyectoEntidad, solicitud.Puntuacion, inscripcionEntidad, votanteEntidad, votacionEntidad, solicitud.EsAnonimo, solicitud.Comentario, dimensionesValorDomain);

            voto.ProcesarVoto(estrategia);

            await _votoRepositorio.AddAsync(voto);
            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("VotoEmitido", solicitud.Votacion.votacionId);
            await _sujetoPresentacion.NotificarAsync("VotoRecibido", proyectoEntidad.proyectoId);

            return voto.votoId;
        }

        public async Task EliminarVotoAsync(int votoId)
        {
            var voto = await _votoRepositorio.AsQueryable()
                .Include(v => v.votacion)
                .FirstOrDefaultAsync(v => v.votoId == votoId);

            if (voto == null)
                throw new KeyNotFoundException($"El voto con ID {votoId} no existe.");

            int votacionId = voto.votacion.votacionId;

            await _votoRepositorio.DeleteAsync(votoId);
            await _uow.SaveChangesAsync();
            await _sujetoPresentacion.NotificarAsync("VotoEmitido", votacionId);
        }

        public async Task<InscripcionDTO> RegistrarInscripcionAsync(InscripcionDTO dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var existente = await _inscripcionRepositorio.AsQueryable()
                                .FirstOrDefaultAsync(i => i.usuarioId == dto.usuarioId && i.eventoId == dto.eventoId);

            if (existente != null)
            {
                return new InscripcionDTO
                {
                    inscripcionId = existente.inscripcionId,
                    usuarioId = existente.usuarioId,
                    eventoId = existente.eventoId,
                    rol = (RolDTO)existente.rol,
                    usuario = dto.usuario,
                    evento = dto.evento
                };
            }

            var usuarioEntidad = await _usuarioRepositorio.GetByIdAsync(dto.usuarioId);
            if (usuarioEntidad == null) throw new KeyNotFoundException($"El usuario con ID {dto.usuarioId} no existe.");

            var eventoEntidad = await _eventoRepositorio.GetByIdAsync(dto.eventoId);
            if (eventoEntidad == null) throw new KeyNotFoundException($"El evento con ID {dto.eventoId} no existe.");

            var ahora = DateTime.UtcNow;

            if ((Rol)dto.rol == Rol.Participante || (Rol)dto.rol == Rol.Administrador)
            {
                if (ahora >= eventoEntidad.fechaHoraInicio)
                    throw new InvalidOperationException(
                        $"No es posible inscribirse como {dto.rol} una vez el evento ha comenzado.");
            }

            if ((Rol)dto.rol == Rol.Jurado)
            {
                var votaciones = await _votacionRepositorio.AsQueryable()
                    .Where(v => v.categoria.evento.eventoId == dto.eventoId)
                    .ToListAsync();

                bool primeraVotacionEmpezada = votaciones.Any(v => DateTime.UtcNow >= v.fechaHoraInicio);
                if (primeraVotacionEmpezada)
                    throw new InvalidOperationException(
                        "No es posible inscribirse como Jurado una vez ha comenzado la primera votación.");
            }

            var nueva = new Inscripcion((Rol)dto.rol, usuarioEntidad, eventoEntidad);
            await _inscripcionRepositorio.AddAsync(nueva);
            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("UsuarioInscrito", dto.eventoId);
            await _sujetoEvento.NotificarAsync(dto.eventoId, "NuevaInscripcion", "");

            return new InscripcionDTO
            {
                inscripcionId = nueva.inscripcionId,
                usuarioId = nueva.usuarioId,
                eventoId = nueva.eventoId,
                rol = (RolDTO)nueva.rol,
                usuario = dto.usuario,
                evento = dto.evento
            };
        }

        public async Task<int> ObtenerVotosDisponiblesAsync(int eventoId, int usuarioId, VotacionDTO votacion)
        {
            EstrategiaVotosDisponiblesCreator creator = votacion.modoVotacion switch
            {
                0 => new EstrategiaVotosDisponiblesSimpleCreator(),
                1 => new EstrategiaVotosDisponiblesPuntuacionCreator(),
                2 => new EstrategiaVotosDisponiblesBaremadoCreator(),
                _ => throw new ArgumentException("Modo de votación no reconocido.")
            };
            var estrategia = creator.Crear();

            int puntosGastados = estrategia.RequierePuntosGastados
                ? await ObtenerPuntosGastadosAsync(eventoId, usuarioId, votacion.votacionId)
                : 0;

            int votosRealizados = estrategia.RequiereVotosRealizados
                ? await ObtenerVotosRealizadosAsync(eventoId, usuarioId, votacion.votacionId)
                : 0;

            int totalProyectosCategoria = estrategia.RequiereTotalProyectosCategoria && votacion.categoria != null
                ? await ObtenerTotalProyectosPorCategoriaAsync(votacion.categoria.categoriaId)
                : 0;

            return estrategia.Calcular(votacion, votosRealizados, puntosGastados, totalProyectosCategoria);
        }

        private async Task<int> ObtenerPuntosGastadosAsync(int eventoId, int usuarioId, int votacionId)
        {
            return await _votoRepositorio.AsQueryable()
                .Where(v => v.votante.usuarioId == usuarioId &&
                            v.inscripcion != null &&
                            v.inscripcion.eventoId == eventoId &&
                            v.votacion.votacionId == votacionId)
                .SumAsync(v => v.puntuacion);
        }

        private async Task<int> ObtenerVotosRealizadosAsync(int eventoId, int usuarioId, int votacionId)
        {
            return await _votoRepositorio.AsQueryable()
                .CountAsync(v => v.votante.usuarioId == usuarioId &&
                                 v.inscripcion != null &&
                                 v.inscripcion.eventoId == eventoId &&
                                 v.votacion.votacionId == votacionId);
        }

        private async Task<int> ObtenerTotalProyectosPorCategoriaAsync(int categoriaId)
        {
            return await _proyectoRepositorio.AsQueryable()
                .CountAsync(p => p.Categorias.Any(c => c.categoriaId == categoriaId));
        }

        public async Task<List<DimensionValorDTO>> ObtenerDimensionesPorPlantillaDeBaremosAsync(int plantillaSeleccionada)
        {
            PlantillaBaremosCreator creator = plantillaSeleccionada switch
            {
                (int)PlantillaBaremosId.Hackathon => new PlantillaBaremosHackathonCreator(),
                (int)PlantillaBaremosId.Cientifico => new PlantillaBaremosCientificoCreator(),
                _ => throw new ArgumentException("Plantilla de baremos no válida.", nameof(plantillaSeleccionada))
            };

            var plantilla = creator.Crear();
            var dimensiones = plantilla.CrearDimensiones();

            return await Task.FromResult(dimensiones.Select(d => new DimensionValorDTO
            {
                nombre = d.nombre,
                peso = d.peso,
                valor = d.valor,
                comentarioDimensionValor = d.comentarioDimensionValor
            }).ToList());
        }

        public async Task EliminarVotosDeVotacionAsync(int votacionId)
        {
            var votos = await _votoRepositorio.AsQueryable()
                               .Where(v => v.votacion.votacionId == votacionId)
                               .ToListAsync();
            foreach (var voto in votos)
            {
                await _votoRepositorio.DeleteAsync(voto.votoId);
            }
            await _uow.SaveChangesAsync();
        }
        #endregion

        #region Configuración de votación
        public async Task<int> CrearVotacionAsync(VotacionDTO dto, int categoriaId)
        {
            Categoria categoria = await _categoriaRepositorio.GetByIdAsync(categoriaId);
            if (categoria == null) throw new KeyNotFoundException($"La categoría con ID {categoriaId} no existe.");

            DateTime fechaHoraInicio = NormalizarFechaUtc(dto.fechaHoraInicio);
            DateTime fechaHoraFin = NormalizarFechaUtc(dto.fechaHoraFin);

            Votacion votacion = new Votacion(dto.nombre, categoria, dto.modoVotacion, dto.plantillaBaremosAsignada, dto.tipoJurado, dto.votosTotales, dto.votosAnonimos, dto.comentarios, dto.comentariosObligatorios, dto.autovoto, dto.pausada, fechaHoraInicio, fechaHoraFin, dto.puntosMaximos);
            await _votacionRepositorio.AddAsync(votacion);

            if (dto.Premios != null && dto.Premios.Any())
            {
                foreach (var pDto in dto.Premios)
                {
                    Premio nuevoPremio = new Premio(0, pDto.nombre, pDto.descripcion, votacion, null);
                    await _premioRepositorio.AddAsync(nuevoPremio);
                }
            }

            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("VotacionActualizada", categoria.eventoId);

            return votacion.votacionId;
        }

        public async Task ActualizarVotacionAsync(VotacionDTO dto)
        {
            Votacion votacion = await _votacionRepositorio.AsQueryable()
                                                   .Include(v => v.Premios)
                                                   .Include(v => v.categoria)
                                                   .FirstOrDefaultAsync(v => v.votacionId == dto.votacionId);
            if (votacion == null)
                throw new KeyNotFoundException($"La votación con ID {dto.votacionId} no existe.");

            DateTime fechaHoraInicio = NormalizarFechaUtc(dto.fechaHoraInicio);
            DateTime fechaHoraFin = NormalizarFechaUtc(dto.fechaHoraFin);
            var ahora = DateTime.UtcNow;

            // Capturar estado ANTERIOR para detectar transiciones
            bool eraActiva = !votacion.pausada
                             && votacion.fechaHoraInicio <= ahora
                             && ahora <= votacion.fechaHoraFin;
            bool estabaCerrada = ahora > votacion.fechaHoraFin;
            bool eraPausada = votacion.pausada;

            votacion.nombre = dto.nombre;
            votacion.modoVotacion = dto.modoVotacion;
            votacion.plantillaBaremosAsignada = dto.plantillaBaremosAsignada;
            votacion.tipoJurado = dto.tipoJurado;
            votacion.votosTotales = dto.votosTotales;
            votacion.votosAnonimos = dto.votosAnonimos;
            votacion.comentarios = dto.comentarios;
            votacion.comentariosObligatorios = dto.comentariosObligatorios;
            votacion.autovoto = dto.autovoto;
            votacion.pausada = dto.pausada;
            votacion.puntosMaximos = dto.puntosMaximos;
            votacion.fechaHoraInicio = fechaHoraInicio;
            votacion.fechaHoraFin = fechaHoraFin;

            // Gestionar Premios
            if (votacion.Premios == null) votacion.Premios = new List<Premio>();

            var idsNuevos = dto.Premios?.Select(p => p.premioId).ToList() ?? new List<int>();
            var premiosAEliminar = votacion.Premios.Where(p => !idsNuevos.Contains(p.premioId)).ToList();

            foreach (var p in premiosAEliminar)
            {
                await _premioRepositorio.DeleteAsync(p.premioId);
            }

            if (dto.Premios != null)
            {
                foreach (var pDto in dto.Premios)
                {
                    if (pDto.premioId == 0) // Nuevo
                    {
                        await _premioRepositorio.AddAsync(new Premio(0, pDto.nombre, pDto.descripcion, votacion, null));
                    }
                    else
                    {
                        var pEx = votacion.Premios.FirstOrDefault(x => x.premioId == pDto.premioId);
                        if (pEx != null)
                        {
                            pEx.nombre = pDto.nombre;
                            pEx.descripcion = pDto.descripcion;
                            await _premioRepositorio.UpdateAsync(pEx);
                        }
                    }
                }
            }

            await _votacionRepositorio.UpdateAsync(votacion);
            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("VotacionActualizada", dto.votacionId);

            // Detectar transiciones de estado y notificar
            bool esActiva = !votacion.pausada
                            && votacion.fechaHoraInicio <= ahora
                            && ahora <= votacion.fechaHoraFin;
            bool estaCerrada = ahora > votacion.fechaHoraFin;
            bool estaPausada = votacion.pausada;

            if (!eraActiva && esActiva)
            {
                if (eraPausada && !estaPausada)
                {
                    // Votación reanudada
                    await _sujetoVotacion.NotificarAsync(votacion.votacionId, "Reanudada", votacion.nombre);
                }
                else
                {
                    // Votación pasó a activa (p.ej. "Abrir ahora")
                    await _sujetoVotacion.NotificarAsync(votacion.votacionId, "Inicio", votacion.nombre);
                }
            }
            else if (!estabaCerrada && estaCerrada)
            {
                // Votación pasó a cerrada al cambiar la fecha de fin al pasado
                await _sujetoVotacion.NotificarAsync(votacion.votacionId, "Cierre", votacion.nombre);
            }
            else if (!eraPausada && estaPausada)
            {
                // Votación fue pausada
                await _sujetoVotacion.NotificarAsync(votacion.votacionId, "Pausada", votacion.nombre);
            }

            await _sujetoPresentacion.NotificarAsync("EventoActualizado", votacion.categoria.eventoId);
        }

        public async Task CerrarVotacionAsync(int votacionId)
        {
            Votacion votacion = await _votacionRepositorio.GetByIdAsync(votacionId);
            if (votacion == null) throw new KeyNotFoundException($"La votación con ID {votacionId} no existe.");

            votacion.fechaHoraFin = DateTime.UtcNow;
            await _votacionRepositorio.UpdateAsync(votacion);
            await _uow.SaveChangesAsync();

            // Notificar a los observadores sobre el cierre
            await _sujetoVotacion.NotificarAsync(votacion.votacionId, "Cierre", votacion.nombre);
        }

        public async Task EliminarVotacionAsync(int votacionId)
        {
            var votacion = await _votacionRepositorio.GetByIdAsync(votacionId);
            if (votacion == null) throw new KeyNotFoundException($"La votación con ID {votacionId} no existe.");

            if (votacion.fechaHoraInicio <= DateTime.UtcNow)
                throw new InvalidOperationException("No se puede eliminar una votación que ya ha comenzado.");

            await _votacionRepositorio.DeleteAsync(votacionId);
            await _uow.SaveChangesAsync();
        }

        public async Task ActualizarEstadoVotacionesMasivoAsync(List<int> votacionIds, string accion, EventoDTO evento)
        {
            if (votacionIds == null || !votacionIds.Any()) return;

            evento.fechaHoraInicio = NormalizarFechaUtc(evento.fechaHoraInicio);
            evento.fechaHoraFin = NormalizarFechaUtc(evento.fechaHoraFin);

            var votaciones = await _votacionRepositorio.AsQueryable()
                                .Where(v => votacionIds.Contains(v.votacionId))
                                .ToListAsync();

            var ahora = DateTime.UtcNow;
            var errores = new List<string>();
            var exitosas = new List<(int Id, string Nombre, string EventoTipo)>();

            foreach (var v in votaciones)
            {
                try
                {
                    AplicarAccionEstadoVotacion(v, accion, evento, ahora);
                    await _votacionRepositorio.UpdateAsync(v);

                    string? tipoEvento = accion.ToLower() switch
                    {
                        "abrir" => "Inicio",
                        "cerrar" => "Cierre",
                        "reabrir" => "Inicio",
                        _ => null
                    };

                    if (tipoEvento != null)
                    {
                        exitosas.Add((v.votacionId, v.nombre, tipoEvento));
                    }
                }
                catch (Exception ex)
                {
                    errores.Add($"- {v.nombre}: {ex.Message}");
                }
            }
            await _uow.SaveChangesAsync();

            // Notificar tras guardar en la base de datos
            foreach (var (id, nombre, eventoTipo) in exitosas)
            {
                try
                {
                    await _sujetoVotacion.NotificarAsync(id, eventoTipo, nombre);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error al notificar observador para la votación {nombre}: {ex.Message}");
                }
            }

            if (errores.Count == votacionIds.Count)
            {
                var resumen = string.Join("\n", errores);
                throw new AggregateException($"Ninguna de las votaciones pudo ser actualizada:\n{resumen}");
            }
            else if (errores.Any())
            {
                var resumen = string.Join("\n", errores);
                throw new InvalidOperationException($"Algunas votaciones no se pudieron actualizar:\n{resumen}");
            }
        }

        private static void AplicarAccionEstadoVotacion(Votacion votacion, string accion, EventoDTO evento, DateTime ahora)
        {
            switch (accion.ToLower())
            {
                case "pausar":
                    PausarVotacion(votacion, ahora);
                    break;
                case "reanudar":
                    ReanudarVotacion(votacion, ahora);
                    break;
                case "abrir":
                    AbrirVotacion(votacion, evento, ahora);
                    break;
                case "cerrar":
                    CerrarVotacion(votacion, ahora);
                    break;
                case "reabrir":
                    ReabrirVotacion(votacion, evento, ahora);
                    break;
                default:
                    throw new ArgumentException($"Acción no soportada: {accion}", nameof(accion));
            }
        }

        private static void PausarVotacion(Votacion votacion, DateTime ahora)
        {
            if (votacion.fechaHoraFin < ahora)
                throw new InvalidOperationException($"La votación '{votacion.nombre}' ya finalizó.");
            if (votacion.fechaHoraInicio > ahora)
                throw new InvalidOperationException($"La votación '{votacion.nombre}' aún no ha comenzado.");
            if (votacion.pausada)
                throw new InvalidOperationException($"La votación '{votacion.nombre}' ya está pausada.");

            votacion.pausada = true;
        }

        private static void ReanudarVotacion(Votacion votacion, DateTime ahora)
        {
            if (votacion.fechaHoraFin < ahora)
                throw new InvalidOperationException($"La votación '{votacion.nombre}' ya finalizó.");
            if (!votacion.pausada)
                throw new InvalidOperationException($"La votación '{votacion.nombre}' no está pausada.");

            votacion.pausada = false;
        }

        private static void AbrirVotacion(Votacion votacion, EventoDTO evento, DateTime ahora)
        {
            if (ahora > NormalizarFechaUtc(evento.fechaHoraFin))
                throw new InvalidOperationException("El evento ya ha finalizado globalmente.");

            if (votacion.fechaHoraFin < ahora)
                throw new InvalidOperationException($"La votación '{votacion.nombre}' ya expiró por su fecha de fin.");

            if (votacion.fechaHoraInicio <= ahora && !votacion.pausada)
                throw new InvalidOperationException($"La votación '{votacion.nombre}' ya está abierta y en curso.");

            votacion.fechaHoraInicio = ahora;
            votacion.pausada = false;
        }

        private static void CerrarVotacion(Votacion votacion, DateTime ahora)
        {
            if (votacion.fechaHoraFin < ahora)
                throw new InvalidOperationException($"La votación '{votacion.nombre}' ya estaba cerrada.");

            votacion.fechaHoraFin = ahora;
        }

        private static void ReabrirVotacion(Votacion votacion, EventoDTO evento, DateTime ahora)
        {
            DateTime nuevaFechaFin = ahora.AddHours(1);

            if (nuevaFechaFin > NormalizarFechaUtc(evento.fechaHoraFin))
                throw new InvalidOperationException($"No se puede reabrir '{votacion.nombre}': el tiempo extra excede el fin del evento.");

            if (votacion.fechaHoraFin > ahora && !votacion.pausada)
                throw new InvalidOperationException($"La votación '{votacion.nombre}' todavía está abierta.");

            votacion.fechaHoraFin = nuevaFechaFin;
            votacion.pausada = false;
        }

        public async Task IncrementarVotosTotalesPorProyectoAsync(int proyectoId)
        {
            var proyecto = await _proyectoRepositorio.GetByIdAsync(proyectoId);

            if (proyecto == null || proyecto.Categorias == null || !proyecto.Categorias.Any()) return;

            var categoriaIds = proyecto.Categorias.Select(c => c.categoriaId).ToList();

            var votaciones = await _votacionRepositorio.AsQueryable()
                                .Where(v => categoriaIds.Contains(v.categoria.categoriaId)
                                            && v.modoVotacion != 0)
                                .ToListAsync();

            foreach (var v in votaciones)
            {
                v.votosTotales++;
                await _votacionRepositorio.UpdateAsync(v);
            }

            await _uow.SaveChangesAsync();
        }
        #endregion

        #region Funciones generales
        public async Task<List<EventoDTO>> ObtenerEventosPredAsync()
        {
            var entities = await _eventoRepositorio.AsQueryable()
                                                   .OfType<EventoPred>()
                                                   .AsNoTracking() // No guarda estado (ahorra RAM)
                                                   .ToListAsync();

            return entities.Select(e => e.MapearAEventoDTO()).ToList();
        }

        public async Task<EventoDTO> ObtenerEventoPorIdAsync(int id)
        {
            var e = await _eventoRepositorio.GetByIdAsync(id);

            if (e == null) return null;

            return e.MapearAEventoDTO();
        }

        public async Task<List<VotoDTO>> ObtenerVotosPorEventoAsync(int eventoId)
        {
            var votosDto = await _votoRepositorio.AsQueryable()
                .Include(v => v.inscripcion)
                .Include(v => v.proyecto)
                .Include(v => v.votante)
                .Include(v => v.votacion)
                        .ThenInclude(vot => vot.categoria)
                .Where(v => v.inscripcion != null && v.inscripcion.eventoId == eventoId)
                .Select(v => v.MapearAVotoDTO())
                .AsNoTracking()
                .ToListAsync();
            return votosDto;
        }

        public async Task<CategoriaDTO> ObtenerCategoriaPorIdAsync(int categoriaId)
        {
            var c = await _categoriaRepositorio.GetByIdAsync(categoriaId);
            if (c == null) return null;
            return c.MapearACategoriaDTO();
        }

        public async Task<List<CategoriaDTO>> ObtenerCategoriasPorEventoAsync(int eventoId)
        {
            var categorias = await _categoriaRepositorio.AsQueryable()
                                                .Where(c => c.eventoId == eventoId)
                                                .AsNoTracking()
                                                .ToListAsync();

            return categorias.Select<Categoria, CategoriaDTO>(c => c.MapearACategoriaDTO()).ToList();
        }

        public async Task<List<VotacionDTO>> ObtenerVotacionesPorCategoriaAsync(int categoriaId)
        {
            var votaciones = await _votacionRepositorio.AsQueryable()
             .Include(v => v.categoria)
                .Include(v => v.Premios)
                .Where(v => v.categoria.categoriaId == categoriaId)
                .AsNoTracking()
                .ToListAsync();

            return votaciones.Select(v => new VotacionDTO
            {
                votacionId = v.votacionId,
                nombre = v.nombre,
                categoria = v.categoria == null ? null : v.categoria.MapearACategoriaDTO(),
                modoVotacion = v.modoVotacion,
                tipoJurado = v.tipoJurado,
                votosTotales = v.votosTotales,
                votosAnonimos = v.votosAnonimos,
                plantillaBaremosAsignada = v.plantillaBaremosAsignada,
                comentarios = v.comentarios,
                comentariosObligatorios = v.comentariosObligatorios,
                autovoto = v.autovoto,
                pausada = v.pausada,
                fechaHoraInicio = v.fechaHoraInicio,
                fechaHoraFin = v.fechaHoraFin,
                puntosMaximos = v.puntosMaximos,
                Premios = v.Premios?.Select(p => p.MapearAPremioDTO()).ToList() ?? new List<PremioDTO>()
            }).ToList();
        }

        public async Task<VotacionDTO> ObtenerVotacionPorIdAsync(int votacionId)
        {
            var votacion = await _votacionRepositorio.AsQueryable()
                .Include(v => v.categoria)
                .Include(v => v.Premios)
                .FirstOrDefaultAsync(v => v.votacionId == votacionId);

            if (votacion == null) return null;
            return new VotacionDTO
            {
                votacionId = votacion.votacionId,
                nombre = votacion.nombre,
                categoria = votacion.categoria == null ? null : votacion.categoria.MapearACategoriaDTO(),
                modoVotacion = votacion.modoVotacion,
                tipoJurado = votacion.tipoJurado,
                votosTotales = votacion.votosTotales,
                votosAnonimos = votacion.votosAnonimos,
                plantillaBaremosAsignada = votacion.plantillaBaremosAsignada,
                comentarios = votacion.comentarios,
                comentariosObligatorios = votacion.comentariosObligatorios,
                autovoto = votacion.autovoto,
                pausada = votacion.pausada,
                fechaHoraInicio = votacion.fechaHoraInicio,
                fechaHoraFin = votacion.fechaHoraFin,
                puntosMaximos = votacion.puntosMaximos,
                Premios = votacion.Premios?.Select(p => p.MapearAPremioDTO()).ToList() ?? new List<PremioDTO>()
            };
        }

        public async Task<List<ProyectoDTO>> ObtenerProyectosVerificadosPorEventoAsync(int eventoId)
        {
            var proyectos = await _proyectoRepositorio.AsQueryable()
                            .Include(p => p.usuario)
                            .Include(p => p.Categorias)
                            .Where(p => p.eventoId == eventoId &&
                                _inscripcionRepositorio.AsQueryable()
                                .Any(i => i.usuarioId == p.usuarioId && i.eventoId == eventoId && i.verificado))
                            .AsNoTracking()
                            .ToListAsync();

            return proyectos.Select<Proyecto, ProyectoDTO>(p => p.MapearAProyectoDTO()).ToList();
        }

        public async Task<List<ProyectoDTO>> ObtenerProyectosPorEventoAsync(int eventoId)
        {
            var proyectos = await _proyectoRepositorio.AsQueryable()
                            .Include(p => p.usuario)
                            .Include(p => p.Categorias)
                            .Where(p => p.eventoId == eventoId)
                            .AsNoTracking()
                            .ToListAsync();

            return proyectos.Select<Proyecto, ProyectoDTO>(p => p.MapearAProyectoDTO()).ToList();
        }

        public async Task<List<ProyectoDTO>> ObtenerProyectosPorCategoriaAsync(int categoriaId)
        {
            var proyectos = await _proyectoRepositorio.AsQueryable()
                                .Include(p => p.usuario)
                                .Include(p => p.Categorias)
                                .Where(p => p.Categorias.Any(c => c.categoriaId == categoriaId))
                                .AsNoTracking()
                                .ToListAsync();

            return proyectos.Select(p => p.MapearAProyectoDTO()).ToList();
        }

        public async Task ResetearBaseDeDatosAsync()
        {
            await _uow.ResetDataBaseAsync();
        }

        public async Task<List<ProyectoDTO>> ObtenerProyectosPorUsuarioAsync(int usuarioId, int eventoId)
        {
            var proyectos = await _proyectoRepositorio.AsQueryable()
                            .Where(p => p.usuarioId == usuarioId && p.eventoId == eventoId)
                            .Include(p => p.usuario)
                            .Include(p => p.Categorias)
                            .ToListAsync();
            return proyectos.Select(p => p.MapearAProyectoDTO()).ToList();
        }

        public async Task<ProyectoDTO> ObtenerProyectoPorIdAsync(int proyectoId)
        {
            var proyecto = await _proyectoRepositorio.AsQueryable()
                .Include(p => p.Categorias)
                .Include(p => p.usuario)
                .FirstOrDefaultAsync(p => p.proyectoId == proyectoId);

            return proyecto.MapearAProyectoDTO();
        }

        public async Task<ProyectoDataDTO> ObtenerDatosParaHojaRutaAsync(int proyectoId)
        {
            var proyectoDTO = await ObtenerProyectoPorIdAsync(proyectoId);
            if (proyectoDTO == null) return null;

            var autor = proyectoDTO.Usuario?.nombre ?? "Usuario Desconocido";

            // Obtener todos los votos del proyecto para calcular la media
            var votos = await _votoRepositorio.AsQueryable()
                .Include(v => v.proyecto)
                .Include(v => v.votante)
                .Include(v => v.votacion)
                    .ThenInclude(v => v.categoria)
                .Include(v => v.inscripcion)
                    .ThenInclude(i => i.evento)
                .Include(v => v.DimensionesValor)
                .Where(v => v.proyecto.proyectoId == proyectoId)
                .AsNoTracking()
                .ToListAsync();

            double notaMedia = 0;
            // La nota media se inyecta posteriormente desde el Dashboard, 
            // no es necesario calcularla aquí.

            return new ProyectoDataDTO
            {
                Proyecto = proyectoDTO,
                Autor = autor,
                NotaMedia = notaMedia,
                Votos = votos.Select(v => v.MapearAVotoDTO()).ToList()
            };
        }

        public async Task<int> ObtenerTotalParticipantesPorEventoAsync(int eventoId)
        {
            return await _inscripcionRepositorio.AsQueryable()
                .Where(i => i.eventoId == eventoId && (RolDTO)i.rol == RolDTO.Participante)
                .CountAsync();
        }

        public async Task<int> ObtenerTotalVotosProyectoAsync(int proyectoId)
        {
            return await _votoRepositorio.AsQueryable()
                .Where(v => v.proyecto.proyectoId == proyectoId)
                .CountAsync();
        }

        public async Task<Dictionary<int, int>> ObtenerConteoTotalParticipantesPorEventosAsync(List<int> eventoIds)
        {
            return await _inscripcionRepositorio.AsQueryable()
                .Where(i => eventoIds.Contains(i.eventoId) && (RolDTO)i.rol == RolDTO.Participante)
                .GroupBy(i => i.eventoId)
                .Select(g => new { EventoId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.EventoId, x => x.Count);
        }

        public async Task<Dictionary<int, int>> ObtenerConteoProyectosPorEventosAsync(List<int> eventoIds)
        {
            return await _proyectoRepositorio.AsQueryable()
                .Where(p => eventoIds.Contains(p.eventoId))
                .GroupBy(p => p.eventoId) //Lista de ids de los proyectos agrupados por eventoId
                .Select(g => new { EventoId = g.Key, Count = g.Count() }) //Dupla de datos
                .ToDictionaryAsync(x => x.EventoId, x => x.Count); //Diccionario
        }
        public async Task<List<VotoDTO>> ObtenerVotosPorProyectosDeUsuarioAsync(int usuarioId)
        {
            var votos = await _votoRepositorio.AsQueryable()
                .Include(v => v.proyecto)
                .Include(v => v.votante)
                .Include(v => v.votacion)
                    .ThenInclude(v => v.categoria)
                .Include(v => v.inscripcion)
                    .ThenInclude(i => i.evento)
                .Include(v => v.DimensionesValor)
                .Where(v => v.proyecto.usuarioId == usuarioId && !string.IsNullOrEmpty(v.comentario))
                .AsNoTracking()
                .ToListAsync();

            var votosDto = votos.Select(v => v.MapearAVotoDTO()).ToList();

            return votosDto;
        }

        public async Task<List<DashboardContextoDTO>> ObtenerContextosDashboardAsync(int proyectoId)
        {
            var proyecto = await _proyectoRepositorio.AsQueryable()
                .Include(p => p.Categorias)
                .FirstOrDefaultAsync(p => p.proyectoId == proyectoId);

            if (proyecto?.Categorias == null || !proyecto.Categorias.Any())
            {
                return new List<DashboardContextoDTO>();
            }

            var categoriaIds = proyecto.Categorias.Select(c => c.categoriaId).ToList();

            return await _votacionRepositorio.AsQueryable()
                .Include(v => v.categoria)
                .Where(v => categoriaIds.Contains(v.categoria.categoriaId))
                .OrderBy(v => v.categoria.nombre)
                .ThenByDescending(v => v.fechaHoraInicio)
                .Select(v => new DashboardContextoDTO
                {
                    ProyectoId = proyectoId,
                    CategoriaId = v.categoria.categoriaId,
                    VotacionId = v.votacionId,
                    NombreCategoria = v.categoria.nombre,
                    NombreVotacion = v.nombre,
                    ModoVotacion = v.modoVotacion,
                    PuntosMaximos = v.puntosMaximos
                })
                .ToListAsync();
        }

        public async Task<DashboardParticipanteDTO> ObtenerDashboardParticipanteAsync(int proyectoId)
        {
            var primerContexto = (await ObtenerContextosDashboardAsync(proyectoId)).FirstOrDefault();
            if (primerContexto != null)
            {
                return await ObtenerDashboardParticipanteAsync(
                    primerContexto.ProyectoId,
                    primerContexto.CategoriaId,
                    primerContexto.VotacionId);
            }

            var proyectoSinVotaciones = await _proyectoRepositorio.AsQueryable()
                .Include(p => p.evento)
                .Include(p => p.usuario)
                .FirstOrDefaultAsync(p => p.proyectoId == proyectoId);

            if (proyectoSinVotaciones == null) return null;

            return new DashboardParticipanteDTO
            {
                ProyectoId = proyectoSinVotaciones.proyectoId,
                TituloProyecto = proyectoSinVotaciones.titulo,
                Autor = proyectoSinVotaciones.usuario?.nombre ?? "Usuario desconocido",
                NombreEvento = proyectoSinVotaciones.evento?.nombre ?? "Evento desconocido",
                NombreCategoria = "Sin categoría",
                NombreVotacion = "Sin votación",
                ModoVotacion = 0,
                PuntosMaximos = 0,
                PuntuacionMedia = 0,
                MediaGlobalCategoria = 0,
                MejorPuntuacionCategoria = 0,
                PosicionRanking = 1,
                TotalProyectosEnCategoria = 1,
                TotalVotosRecibidos = 0
            };
        }

        public async Task<DashboardParticipanteDTO> ObtenerDashboardParticipanteAsync(int proyectoId, int categoriaId, int votacionId)
        {
            var proyecto = await _proyectoRepositorio.AsQueryable()
                .Include(p => p.Categorias)
                .Include(p => p.evento)
                .Include(p => p.usuario)
                .FirstOrDefaultAsync(p => p.proyectoId == proyectoId);

            if (proyecto == null) return null;

            var categoria = proyecto.Categorias?.FirstOrDefault(c => c.categoriaId == categoriaId);
            if (categoria == null)
            {
                return new DashboardParticipanteDTO
                {
                    ProyectoId = proyecto.proyectoId,
                    TituloProyecto = proyecto.titulo,
                    Autor = proyecto.usuario?.nombre ?? "Usuario desconocido",
                    NombreEvento = proyecto.evento?.nombre ?? "Evento desconocido",
                    NombreCategoria = "Categoría no encontrada",
                    NombreVotacion = "Sin votación",
                    ModoVotacion = 0,
                    PuntosMaximos = 0,
                    PuntuacionMedia = 0,
                    MediaGlobalCategoria = 0,
                    MejorPuntuacionCategoria = 0,
                    PosicionRanking = 1,
                    TotalProyectosEnCategoria = 1,
                    TotalVotosRecibidos = 0
                };
            }

            var votacionSeleccionada = await _votacionRepositorio.AsQueryable()
                .Include(v => v.categoria)
                .FirstOrDefaultAsync(v =>
                    v.votacionId == votacionId &&
                    v.categoria.categoriaId == categoria.categoriaId);

            if (votacionSeleccionada == null)
            {
                return new DashboardParticipanteDTO
                {
                    ProyectoId = proyecto.proyectoId,
                    CategoriaId = categoria.categoriaId,
                    VotacionId = votacionId,
                    TituloProyecto = proyecto.titulo,
                    Autor = proyecto.usuario?.nombre ?? "Usuario desconocido",
                    NombreEvento = proyecto.evento?.nombre ?? "Evento desconocido",
                    NombreCategoria = categoria.nombre,
                    NombreVotacion = "Votación no encontrada",
                    ModoVotacion = 0,
                    PuntosMaximos = 0,
                    PuntuacionMedia = 0,
                    MediaGlobalCategoria = 0,
                    MejorPuntuacionCategoria = 0,
                    PosicionRanking = 1,
                    TotalProyectosEnCategoria = 1,
                    TotalVotosRecibidos = 0
                };
            }

            // 1. Obtener todos los votos del proyecto actual
            var votosProyecto = await _votoRepositorio.AsQueryable()
                .Include(v => v.proyecto)
                    .ThenInclude(p => p.Categorias)
                .Include(v => v.proyecto)
                    .ThenInclude(p => p.usuario)
                .Include(v => v.DimensionesValor)
                .Include(v => v.votacion)
                    .ThenInclude(v => v.categoria)
                .Include(v => v.inscripcion)
                    .ThenInclude(i => i.evento)
                .Include(v => v.inscripcion)
                    .ThenInclude(i => i.usuario)
                .Include(v => v.votante)
                .Where(v =>
                    v.proyecto.proyectoId == proyectoId &&
                    v.votacion.votacionId == votacionId)
                .ToListAsync();

            // 2. Obtener todos los votos de todos los proyectos de la misma categoría (para promedios globales y ranking)
            var todosLosVotosCategoria = await _votoRepositorio.AsQueryable()
                .Include(v => v.proyecto)
                    .ThenInclude(p => p.Categorias)
                .Include(v => v.DimensionesValor)
                .Include(v => v.votacion)
                .Where(v =>
                    v.votacion.votacionId == votacionId &&
                    v.proyecto.Categorias.Any(c => c.categoriaId == categoria.categoriaId))
                .ToListAsync();

            var totalProyectos = await _proyectoRepositorio.AsQueryable()
                .CountAsync(p => p.Categorias.Any(c => c.categoriaId == categoria.categoriaId));

            int modoVotacion = votacionSeleccionada.modoVotacion;

            int totalVotantesPosibles = votacionSeleccionada.tipoJurado switch
            {
                0 => await _inscripcionRepositorio.AsQueryable()
                        .CountAsync(i => i.eventoId == proyecto.evento.eventoId
                                      && ((int)i.rol == 0 || (int)i.rol == 1)),
                1 => await _inscripcionRepositorio.AsQueryable()
                        .CountAsync(i => i.eventoId == proyecto.evento.eventoId
                                      && (int)i.rol == 2),
                _ => await _inscripcionRepositorio.AsQueryable()
                        .CountAsync(i => i.eventoId == proyecto.evento.eventoId)
            };

            // 3. Utilizar el Patrón Factory Method + Estrategia para calcular las métricas
            EstrategiaDashboardCreator creator = modoVotacion switch
            {
                0 => new EstrategiaDashboardSimpleCreator(),
                1 => new EstrategiaDashboardPuntuacionCreator(),
                2 => new EstrategiaDashboardBaremadoCreator(),
                _ => throw new ArgumentException("Modo de votación no reconocido para el Dashboard.")
            };

            var estrategia = creator.Crear();
            var dashboard = estrategia.CalcularMetricas(proyecto, categoria, votosProyecto, todosLosVotosCategoria, totalProyectos, totalVotantesPosibles, votacionSeleccionada.puntosMaximos);
            dashboard.CategoriaId = categoria.categoriaId;
            dashboard.VotacionId = votacionSeleccionada.votacionId;
            dashboard.NombreVotacion = votacionSeleccionada.nombre;
            dashboard.ModoVotacion = modoVotacion;
            dashboard.PuntosMaximos = votacionSeleccionada.puntosMaximos;
            dashboard.Autor = proyecto.usuario?.nombre ?? "Usuario desconocido";
            dashboard.TituloProyecto = proyecto.titulo;
            dashboard.NombreEvento = proyecto.evento?.nombre ?? "Evento desconocido";

            if (await ExisteRankingManualAsync(votacionId))
            {
                var rankingFinal = await ObtenerRankingPorVotacionAsync(votacionId);
                var posicion = rankingFinal.FindIndex(r => r.Proyecto.proyectoId == proyectoId);
                dashboard.PosicionRanking = posicion >= 0 ? posicion + 1 : dashboard.PosicionRanking;
            }

            AplicarComparativaGlobal(dashboard, todosLosVotosCategoria, totalProyectos, modoVotacion);

            return dashboard;
        }

        private static void AplicarComparativaGlobal(DashboardParticipanteDTO dashboard, List<Voto> votosContexto, int totalProyectos, int modoVotacion)
        {
            if (totalProyectos <= 0)
            {
                dashboard.MediaGlobalCategoria = 0;
                dashboard.MejorPuntuacionCategoria = 0;
                return;
            }

            if (modoVotacion == 0)
            {
                var votosPorProyecto = votosContexto
                    .GroupBy(v => v.proyecto.proyectoId)
                    .Select(g => g.Count())
                    .ToList();

                dashboard.MediaGlobalCategoria = votosContexto.Count / (double)totalProyectos;
                dashboard.MejorPuntuacionCategoria = votosPorProyecto.Any() ? votosPorProyecto.Max() : 0;
                return;
            }

            if (modoVotacion == 1)
            {
                var puntosPorProyecto = votosContexto
                    .GroupBy(v => v.proyecto.proyectoId)
                    .Select(g => (double)g.Sum(v => v.puntuacion))
                    .ToList();

                dashboard.MediaGlobalCategoria = puntosPorProyecto.Any() ? puntosPorProyecto.Average() : 0;
                dashboard.MejorPuntuacionCategoria = puntosPorProyecto.Any() ? puntosPorProyecto.Max() : 0;
                return;
            }

            var mediasPorProyecto = votosContexto
                .GroupBy(v => v.proyecto.proyectoId)
                .Select(g => modoVotacion == 2
                    ? g.Average(v => v.puntuacionFinal)
                    : g.Average(v => v.puntuacion))
                .ToList();

            dashboard.MediaGlobalCategoria = mediasPorProyecto.Any() ? mediasPorProyecto.Average() : 0;
            dashboard.MejorPuntuacionCategoria = mediasPorProyecto.Any() ? mediasPorProyecto.Max() : 0;
        }

        public async Task<List<VotoDTO>> ObtenerVotosEmitidosPorUsuarioAsync(int usuarioId)
        {
            var votos = await _votoRepositorio.AsQueryable()
                .Include(v => v.proyecto)
                    .ThenInclude(p => p.usuario)
                .Include(v => v.votante)
                .Include(v => v.votacion)
                    .ThenInclude(v => v.categoria)
                .Include(v => v.inscripcion)
                    .ThenInclude(i => i.evento)
                .Include(v => v.DimensionesValor)
                .Where(v => v.votante.usuarioId == usuarioId)
                .AsNoTracking()
                .ToListAsync();

            return votos.Select(v => v.MapearAVotoDTO()).ToList();
        }

        private static DateTime NormalizarFechaUtc(DateTime fecha)
        {
            return fecha.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(fecha, DateTimeKind.Local).ToUniversalTime()
                : fecha.ToUniversalTime();
        }

        public async Task<UsuarioDTO> ObtenerUsuarioLogeado()
        {
            if (_usuarioLogueado == null)
            {
                try
                {
                    var result = await _protectedSessionStorage.GetAsync<int>("userId");
                    if (result.Success && result.Value > 0)
                    {
                        var usuario = await _usuarioRepositorio.AsQueryable().FirstOrDefaultAsync(u => u.usuarioId == result.Value);
                        if (usuario != null)
                        {
                            _usuarioLogueado = usuario;
                        }
                    }
                }
                catch
                {
                    // Javascript interop no disponible durante el pre-renderizado.
                }
            }

            if (_usuarioLogueado == null)
            {
                return null;
            }
            return _usuarioLogueado.MapearAUsuarioDTO();
        }

        public async Task<InscripcionDTO> ObtenerInscripcionUsuarioLogeadoPorEventoAsync(int eventoId) // si no está inscrito devuelve null
        {
            var inscripcion = await _inscripcionRepositorio.AsQueryable()
                .FirstOrDefaultAsync(i => i.usuarioId == _usuarioLogueado.usuarioId && i.eventoId == eventoId);
            if (inscripcion == null) return null;
            return inscripcion.MapearAInscripcionDTO();
        }

        public async Task<List<UsuarioDTO>> ObtenerTodosUsuariosPorEventoAsync(int eventoId)
        {

            var usuariosInscritos = await _inscripcionRepositorio.AsQueryable()
                .Include(i => i.usuario)
                .Where(i => i.eventoId == eventoId)
                .Select(i => i.usuario)
                .AsNoTracking()
                .ToListAsync();

            return usuariosInscritos.Select(u => u.MapearAUsuarioDTO(incluirProyectos: false)).ToList();

        }
        #endregion

        #region Gestión de proyectos

        public async Task ActualizarProyectoAsync(ProyectoDTO proyecto)
        {
            var proyectoExistente = await _proyectoRepositorio.GetByIdAsync(proyecto.proyectoId);
            if (proyectoExistente == null)
            {
                throw new Exception($"El proyecto con ID {proyecto.proyectoId} no existe.");
            }
            else
            {
                proyectoExistente.titulo = proyecto.Titulo;
                proyectoExistente.descripcion = proyecto.Descripcion;
                proyectoExistente.urlPortada = proyecto.urlPortada;
                proyectoExistente.nombreUnicoPortada = proyecto.nombreUnicoPortada;

                // 1. Eliminamos las categorías que ya no están seleccionadas en el DTO
                var categoriasAEliminar = proyectoExistente.Categorias
                    .Where(c => !proyecto.Categorias.Any(dto => dto.categoriaId == c.categoriaId))
                    .ToList();

                foreach (var cat in categoriasAEliminar)
                {
                    proyectoExistente.Categorias.Remove(cat);
                }

                // 2. Añadimos las categorías nuevas que el usuario ha marcado y no estaban antes
                foreach (var catDto in proyecto.Categorias)
                {
                    if (!proyectoExistente.Categorias.Any(c => c.categoriaId == catDto.categoriaId))
                    {
                        var categoriaReal = await _categoriaRepositorio.GetByIdAsync(catDto.categoriaId);
                        if (categoriaReal != null)
                        {
                            proyectoExistente.Categorias.Add(categoriaReal);
                        }
                    }
                }

                await _proyectoRepositorio.UpdateAsync(proyectoExistente);
                await _uow.SaveChangesAsync();

                await _sujetoPresentacion.NotificarAsync("ProyectoActualizado", proyectoExistente.proyectoId);
                await _sujetoEvento.NotificarAsync(proyectoExistente.eventoId, "ProyectoActualizado", $"El proyecto \"{proyectoExistente.titulo}\" ha sido actualizado.");
            }
        }

        #endregion

        #region Proceso de inscripción

        public async Task<InscripcionDTO> ObtenerInscripcionPorUsuarioYEventoAsync(int usuarioId, int eventoId)
        {
            var inscripcion = await _inscripcionRepositorio.AsQueryable()
                                .AsNoTracking()
                                .Include(i => i.usuario)
                                .Include(i => i.evento)
                                .Where(i => i.usuarioId == usuarioId && i.eventoId == eventoId)
                                .FirstOrDefaultAsync();

            if (inscripcion == null)
            {
                return null;
            }
            return inscripcion.MapearAInscripcionDTO();
        }

        public async Task<int> CrearInscripcionAsync(InscripcionDTO dto)
        {
            Usuario usuario = await _usuarioRepositorio.GetByIdAsync(dto.usuarioId);
            Evento evento = await _eventoRepositorio.GetByIdAsync(dto.eventoId);
            Inscripcion inscripcion = new Inscripcion((Rol)dto.rol, usuario, evento);
            await _inscripcionRepositorio.AddAsync(inscripcion);
            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("UsuarioInscrito", dto.eventoId);
            await _sujetoEvento.NotificarAsync(dto.eventoId, "NuevaInscripcion", "");

            return inscripcion.inscripcionId;
        }

        public async Task<List<InscripcionDTO>> ObtenerInscripcionesPorEventoAsync(int eventoId)
        {
            var inscripciones = await _inscripcionRepositorio.AsQueryable()
                .Include(i => i.usuario)
                .Include(i => i.evento)
                .Where(i => i.eventoId == eventoId)
                .AsNoTracking()
                .ToListAsync();

            return inscripciones.Select(i => i.MapearAInscripcionDTO()).ToList();
        }

        #endregion

        #region Gestion de usuarios

        public async Task<List<EventoDTO>> ObtenerEventosInscritos()
        {
            if (_usuarioLogueado == null)
            {
                throw new UnauthorizedAccessException("No hay ningún usuario logueado.");
            }
            var eventos = await _inscripcionRepositorio.AsQueryable()
                                .Include(i => i.evento)
                                .Where(i => i.usuarioId == _usuarioLogueado.usuarioId)
                                .Select(i => i.evento)
                                .AsNoTracking()
                                .ToListAsync();
            return eventos.Select(e => e.MapearAEventoDTO()).ToList();
        }

        public async Task<List<InscripcionDTO>> ObtenerInscripcionesUsuarioLogeadoAsync()
        {
            if (_usuarioLogueado == null)
            {
                throw new UnauthorizedAccessException("No hay ningún usuario logueado.");
            }

            var inscripciones = await _inscripcionRepositorio.AsQueryable()
                                    .Include(i => i.evento)
                                    .Include(i => i.usuario)
                                    .Where(i => i.usuarioId == _usuarioLogueado.usuarioId)
                                    .ToListAsync();

            return inscripciones.Select(i => new InscripcionDTO
            {
                inscripcionId = i.inscripcionId,
                usuarioId = i.usuarioId,
                eventoId = i.eventoId,
                rol = (RolDTO)i.rol,
                evento = i.evento?.MapearAEventoDTO(),
                usuario = new UsuarioDTO { usuarioId = i.usuario.usuarioId, nombre = i.usuario.nombre, email = i.usuario.email }
            }).ToList();
        }

        public async Task ActualizarUsuarioAsync(UsuarioDTO dto)
        {
            if (_usuarioLogueado == null)
            {
                throw new UnauthorizedAccessException("No hay ningún usuario logueado.");
            }
            var usuario = await _usuarioRepositorio.GetByIdAsync(_usuarioLogueado.usuarioId);
            if (usuario == null)
            {
                throw new KeyNotFoundException($"El usuario con ID {_usuarioLogueado.usuarioId} no existe.");
            }

            // Si la imagen ha cambiado, eliminar la anterior de Supabase e incluir la nueva
            if (usuario.nombreUnicoImagenPerfil != dto.nombreUnicoImagenPerfil)
            {
                if (!string.IsNullOrEmpty(usuario.nombreUnicoImagenPerfil))
                {
                    try
                    {
                        var proxy = new GestionArchivosProxy(_gestionArchivos, Rol.Participante, true);
                        string bucket = "imagenes-perfil-usuarios";
                        await proxy.EliminarArchivoAsync(usuario.nombreUnicoImagenPerfil, bucket);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error al eliminar imagen de perfil anterior: {ex.Message}");
                    }
                }

                usuario.urlImagenPerfil = dto.urlImagenPerfil;
                usuario.nombreUnicoImagenPerfil = dto.nombreUnicoImagenPerfil;
            }

            usuario.nombre = dto.nombre;
            usuario.email = dto.email;
            if (!string.IsNullOrEmpty(dto.contrasenya))
            {
                usuario.contrasenya = dto.contrasenya;
            }

            await _usuarioRepositorio.UpdateAsync(usuario);
            await _uow.SaveChangesAsync();

            // Actualizar la sesión local
            _usuarioLogueado = usuario;
        }

        public async Task<(string Url, string NombreUnico)> SubirImagenPerfilTemporalAsync(Stream archivoStream, string nombreArchivo)
        {

            var proxy = new GestionArchivosProxy(_gestionArchivos, Rol.Participante, true);
            string bucket = "imagenes-perfil-usuarios";

            var (url, nombreUnico, _) = await proxy.SubirArchivoAsync(archivoStream, nombreArchivo, bucket);
            return (url, nombreUnico);
        }

        public async Task<string> SubirImagenPerfilAsync(Stream archivoStream, string nombreArchivo)
        {
            if (_usuarioLogueado == null)
            {
                throw new UnauthorizedAccessException("No hay ningún usuario logueado.");
            }
            var usuario = await _usuarioRepositorio.GetByIdAsync(_usuarioLogueado.usuarioId);
            if (usuario == null)
            {
                throw new KeyNotFoundException("Usuario no encontrado.");
            }
            var proxy = new GestionArchivosProxy(_gestionArchivos, Rol.Participante, true);
            string bucket = "imagenes-perfil-usuarios";

            if (!string.IsNullOrEmpty(usuario.nombreUnicoImagenPerfil))
            {
                try
                {
                    await proxy.EliminarArchivoAsync(usuario.nombreUnicoImagenPerfil, bucket);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al eliminar imagen anterior: {ex.Message}");
                }
            }

            var (url, nombreUnico, _) = await proxy.SubirArchivoAsync(archivoStream, nombreArchivo, bucket);
            usuario.urlImagenPerfil = url;
            usuario.nombreUnicoImagenPerfil = nombreUnico;
            await _usuarioRepositorio.UpdateAsync(usuario);
            await _uow.SaveChangesAsync();
            _usuarioLogueado = usuario;
            return url;
        }

        public async Task EliminarImagenPerfilAsync()
        {
            if (_usuarioLogueado == null)
            {
                throw new UnauthorizedAccessException("No hay ningún usuario logueado.");
            }
            var usuario = await _usuarioRepositorio.GetByIdAsync(_usuarioLogueado.usuarioId);

            if (usuario == null || string.IsNullOrEmpty(usuario.nombreUnicoImagenPerfil)) return;

            var proxy = new GestionArchivosProxy(_gestionArchivos, Rol.Participante, true);
            string bucket = "imagenes-perfil-usuarios";

            await proxy.EliminarArchivoAsync(usuario.nombreUnicoImagenPerfil, bucket);

            usuario.urlImagenPerfil = null;
            usuario.nombreUnicoImagenPerfil = null;

            await _usuarioRepositorio.UpdateAsync(usuario);
            await _uow.SaveChangesAsync();
            _usuarioLogueado = usuario;
        }


        public async Task<List<UsuarioDTO>> ObtenerUsuariosAsync()
        {
            var usuarios = await _usuarioRepositorio.AsQueryable()
                .AsNoTracking()
                .ToListAsync();

            return usuarios.Select(u => u.MapearAUsuarioDTO(false)).ToList();
        }

        public async Task<List<UsuarioDTO>> ObtenerUsuariosNoVerificadosAsync(int eventoId)
        {
            var usuarios = await _usuarioRepositorio.AsQueryable()
                .Where(u => _inscripcionRepositorio.AsQueryable()
                    .Any(i => i.usuarioId == u.usuarioId && i.eventoId == eventoId && i.rol == Rol.Participante && !i.verificado))
                .AsNoTracking()
                .ToListAsync();
            return usuarios.Select(u => u.MapearAUsuarioDTO(false)).ToList();
        }

        public async Task VerificarProyectoAsync(int usuarioId, int eventoId)
        {
            var inscripcion = await _inscripcionRepositorio.AsQueryable()
                .FirstOrDefaultAsync(i => i.usuarioId == usuarioId && i.eventoId == eventoId);

            if (inscripcion == null)
                throw new KeyNotFoundException($"No se encontró una inscripción para el usuario con ID {usuarioId} en el evento con ID {eventoId}.");
            if (inscripcion.verificado)
                throw new InvalidOperationException($"El usuario con ID {usuarioId} ya está verificado para el evento con ID {eventoId}.");

            inscripcion.verificado = true;
            await _uow.SaveChangesAsync();

            var usuario = await _usuarioRepositorio.GetByIdAsync(usuarioId);
            var evento = await _eventoRepositorio.GetByIdAsync(eventoId);

            var proyecto = await _proyectoRepositorio.AsQueryable()
                .FirstOrDefaultAsync(p => p.usuarioId == usuarioId && p.eventoId == eventoId);
            var nombreProyecto = proyecto?.titulo ?? "Proyecto";
            await EnviarNotificacionGeneralUsuarioAsync(usuarioId, $"Su proyecto \"{nombreProyecto}\" ha sido verificado en el evento '{evento.nombre}' y ya puede participar.", "verificacion", eventoId);
            if (proyecto != null)
            {
                await _sujetoPresentacion.NotificarAsync("ProyectoVerificado", proyecto.proyectoId);
                await _sujetoEvento.NotificarAsync(eventoId, "ProyectoVerificado", $"El proyecto \"{nombreProyecto}\" de {usuario.nombre} ha sido verificado.");
            }
        }

        #endregion

        #region Gestión de archivos
        public async Task<(string Url, string NombreUnico, long TamanoBytes)> SubirArchivoAsync(Stream archivoStream, string nombreArchivo, string bucket, int eventoId)
        {
            var inscripcion = await ObtenerInscripcionDominioPorEventoAsync(eventoId);
            if (inscripcion == null) throw new UnauthorizedAccessException("Debes estar inscrito para subir archivos.");

            var proxy = new GestionArchivosProxy(_gestionArchivos, inscripcion.rol, false); // al subir archivo, el usuario no es propietario del proyecto aún.
            return await proxy.SubirArchivoAsync(archivoStream, nombreArchivo, bucket);
        }

        public async Task EliminarArchivoAsync(string nombreArchivo, string bucket, int eventoId, bool esPortada)
        {
            var inscripcion = await ObtenerInscripcionDominioPorEventoAsync(eventoId);
            if (inscripcion == null) throw new UnauthorizedAccessException("Debes estar inscrito para eliminar archivos.");

            bool esPropietario = false;
            if (esPortada)
            {
                esPropietario = await _proyectoRepositorio.AsQueryable()
                    .AnyAsync(p => p.usuarioId == _usuarioLogueado.usuarioId
                                && p.nombreUnicoPortada == nombreArchivo);
            }
            else
            {
                esPropietario = await EsPropietarioArchivoAsync(nombreArchivo);
            }

            var proxy = new GestionArchivosProxy(_gestionArchivos, inscripcion.rol, esPropietario);
            await proxy.EliminarArchivoAsync(nombreArchivo, bucket);

            if (!esPortada)
            {
                var proyecto = await _proyectoRepositorio.AsQueryable()
                    .Include(p => p.ArchivosProyecto)
                    .FirstOrDefaultAsync(p => p.usuarioId == _usuarioLogueado.usuarioId
                                            && p.ArchivosProyecto.Any(a => a.nombreUnicoArchivo == nombreArchivo));
                if (proyecto != null)
                {
                    var archivo = proyecto.ArchivosProyecto.FirstOrDefault(a => a.nombreUnicoArchivo == nombreArchivo);
                    if (archivo != null)
                    {
                        proyecto.ArchivosProyecto.Remove(archivo);
                        await _uow.SaveChangesAsync();
                    }

                }
            }
        }

        public async Task<string> ObtenerUrlArchivoAsync(string nombreUnicoArchivo, string bucket, int eventoId)
        {
            var inscripcion = await ObtenerInscripcionDominioPorEventoAsync(eventoId);

            if (inscripcion == null) throw new UnauthorizedAccessException("Debes estar inscrito para ver este archivo.");

            var proxy = new GestionArchivosProxy(_gestionArchivos, inscripcion.rol, false);
            return await proxy.ObtenerUrlArchivoAsync(nombreUnicoArchivo, bucket);
        }

        private async Task<Inscripcion> ObtenerInscripcionDominioPorEventoAsync(int eventoId)
        {
            var inscripcion = await _inscripcionRepositorio.AsQueryable()
                .FirstOrDefaultAsync(i => i.usuarioId == _usuarioLogueado.usuarioId && i.eventoId == eventoId);
            if (inscripcion == null) throw new UnauthorizedAccessException($"Debes estar inscrito en el evento con ID {eventoId}.");
            return inscripcion;
        }

        public async Task<bool> EsPropietarioArchivoAsync(string nombreUnicoArchivo)
        {
            return await _proyectoRepositorio.AsQueryable()
                .AnyAsync(p => p.usuarioId == _usuarioLogueado.usuarioId
                            && p.ArchivosProyecto.Any(a => a.nombreUnicoArchivo == nombreUnicoArchivo));
        }

        public async Task GuardarArchivoProyectoAsync(ArchivoProyectoDTO archivoDTO)
        {
            var proyecto = await _proyectoRepositorio.GetByIdAsync(archivoDTO.proyectoId);
            if (proyecto == null) throw new KeyNotFoundException($"El proyecto con ID {archivoDTO.proyectoId} no existe.");

            var archivo = new ArchivoProyecto(
                archivoDTO.nombreArchivo,
                archivoDTO.nombreUnicoArchivo,
                archivoDTO.urlArchivo,
                archivoDTO.tamanoArchivo
            );
            archivo.proyectoId = archivoDTO.proyectoId;

            proyecto.ArchivosProyecto.Add(archivo);
            await _uow.SaveChangesAsync();
        }

        public async Task<List<ArchivoProyectoDTO>> ObtenerArchivosPorProyectoAsync(int proyectoId)
        {
            var proyecto = await _proyectoRepositorio.AsQueryable()
                .Include(p => p.ArchivosProyecto)
                .FirstOrDefaultAsync(p => p.proyectoId == proyectoId);

            if (proyecto == null) throw new KeyNotFoundException($"El proyecto con ID {proyectoId} no existe.");

            return proyecto.ArchivosProyecto.Select(a => a.MapearAArchivoProyectoDTO()).ToList();
        }
        #endregion

        #region Notificaciones
        public async Task<List<NotificacionDTO>> ObtenerNotificacionesAsync(int usuarioId)
        {
            var notificaciones = await _notificacionRepositorio.AsQueryable()
                                    .Where(n => n.usuarioId == usuarioId)
                                    .OrderByDescending(n => n.fechaCreacion)
                                    .AsNoTracking()
                                    .ToListAsync();
            return notificaciones.Select(n => n.MapearANotificacionDTO()).ToList();
        }

        public async Task MarcarNotificacionComoLeidaAsync(int notificacionId)
        {
            var notif = await _notificacionRepositorio.GetByIdAsync(notificacionId);
            if (notif != null)
            {
                notif.MarcarComoLeida();
                await _notificacionRepositorio.UpdateAsync(notif);
                await _uow.SaveChangesAsync();
            }
        }

        public async Task MarcarTodasNotificacionesComoLeidasAsync(int usuarioId)
        {
            var notificaciones = await _notificacionRepositorio
                .AsQueryable()
                .Where(n => n.usuarioId == usuarioId && !n.leida)
                .ToListAsync();

            foreach (var notif in notificaciones)
            {
                notif.MarcarComoLeida();
            }

            await _uow.SaveChangesAsync();
        }

        public async Task EliminarNotificacionAsync(int notificacionId)
        {
            await _notificacionRepositorio.DeleteAsync(notificacionId);
            await _uow.SaveChangesAsync();
        }

        public async Task EliminarNotificacionesLeidasAsync(int usuarioId)
        {
            var notificacionesLeidas = await _notificacionRepositorio
                .AsQueryable()
                .Where(n => n.usuarioId == usuarioId && n.leida)
                .ToListAsync();

            foreach (var notif in notificacionesLeidas)
            {
                await _notificacionRepositorio.DeleteAsync(notif.notificacionId);
            }

            await _uow.SaveChangesAsync();
        }

        public async Task GenerarNotificacionVotacionAsync(int votacionId, string tipo, string mensaje)
        {
            var votacion = await _votacionRepositorio.AsQueryable()
                                .Include(v => v.categoria)
                                .FirstOrDefaultAsync(v => v.votacionId == votacionId);
            if (votacion == null || votacion.categoria == null) return;


            bool yaExiste = await _notificacionRepositorio.AsQueryable()
                                .AnyAsync(n => n.categoriaId == votacion.categoria.categoriaId
                                            && n.eventoId == votacion.categoria.eventoId
                                            && n.tipo == tipo
                                            && n.mensaje == mensaje);
            if (yaExiste) return;

            var inscripciones = await _inscripcionRepositorio.AsQueryable()
                                .Where(i => i.eventoId == votacion.categoria.eventoId)
                                .ToListAsync();

            await CrearYEnviarNotificacionesAsync(
                inscripciones,
                mensaje,
                tipo,
                votacion.categoria.eventoId,
                votacion.categoria.categoriaId);
        }

        public async Task EnviarNotificacionGeneralUsuarioAsync(int usuarioId, string mensaje, string tipo = "General", int eventoId = 0)
        {
            var notif = new Notificacion(usuarioId, mensaje, tipo, eventoId, 0);
            await _notificacionRepositorio.AddAsync(notif);
            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("NotificacionNueva", usuarioId);
        }

        public async Task GenerarNotificacionEventoAsync(int eventoId, string tipo, string mensaje)
        {
            var inscripciones = await _inscripcionRepositorio.AsQueryable()
                                .Where(i => i.eventoId == eventoId)
                                .ToListAsync();

            await CrearYEnviarNotificacionesAsync(inscripciones, mensaje, tipo, eventoId, 0);
        }

        private async Task CrearYEnviarNotificacionesAsync(IEnumerable<Inscripcion> inscripciones, string mensaje, string tipo, int eventoId, int categoriaId)
        {
            foreach (var inscripcion in inscripciones)
            {
                var notif = new Notificacion(inscripcion.usuarioId, mensaje, tipo, eventoId, categoriaId);
                await _notificacionRepositorio.AddAsync(notif);
            }
            await _uow.SaveChangesAsync();

            foreach (var inscripcion in inscripciones)
            {
                await _sujetoPresentacion.NotificarAsync("NotificacionNueva", inscripcion.usuarioId);
            }
        }
        #endregion

        #region Ranking
        public async Task GuardarRankingManualAsync(int votacionId, List<(int ProyectoId, int Posicion)> posiciones)
        {
            if (_usuarioLogueado == null) throw new UnauthorizedAccessException("No hay ningún usuario logueado.");

            var votacion = await _votacionRepositorio.AsQueryable()
                .Include(v => v.categoria)
                .FirstOrDefaultAsync(v => v.votacionId == votacionId);
            if (votacion == null) throw new KeyNotFoundException($"La votación con ID {votacionId} no existe.");

            var eventoId = votacion.categoria.eventoId;
            var inscripcion = await _inscripcionRepositorio.AsQueryable()
                .FirstOrDefaultAsync(i => i.usuarioId == _usuarioLogueado.usuarioId && i.eventoId == eventoId);

            if (inscripcion == null || inscripcion.rol != Rol.Jurado)
                throw new UnauthorizedAccessException("Solo los usuarios incritos como Jurado pueden modificar el ranking manual.");

            if (DateTime.UtcNow <= votacion.fechaHoraFin)
                throw new InvalidOperationException("No se puede modificar el ranking manual hasta que la votación haya finalizado.");

            if (votacion.categoria.evento.estadoFinalizado)
                throw new InvalidOperationException("No se puede modificar el ranking manual una vez el evento ha sido finalizado.");

            // Borrar el ranking manual anterior de esta votación
            var anteriores = await _rankingManualRepositorio.AsQueryable()
                .Where(r => r.votacionId == votacionId)
                .ToListAsync();

            foreach (var r in anteriores)
                await _rankingManualRepositorio.DeleteAsync(r.rankingManualId);

            // Guardar las nuevas posiciones
            foreach (var (proyectoId, posicion) in posiciones)
            {
                RankingManual nuevoRanking = new RankingManual(votacionId, proyectoId, posicion);
                await _rankingManualRepositorio.AddAsync(nuevoRanking);
            }

            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("RankingManualActualizado", votacionId);
        }

        public async Task<List<(int ProyectoId, int Posicion)>> ObtenerRankingManualPorVotacionAsync(int votacionId)
        {
            var votacion = await _votacionRepositorio.GetByIdAsync(votacionId);
            if (votacion == null)
                throw new KeyNotFoundException($"La votación con ID {votacionId} no existe.");

            var rankingManual = await _rankingManualRepositorio.AsQueryable()
                .Where(r => r.votacionId == votacionId)
                .OrderBy(r => r.posicion)
                .Select(r => new { r.proyectoId, r.posicion })
                .AsNoTracking()
                .ToListAsync();

            return rankingManual.Select(r => (r.proyectoId, r.posicion)).ToList();
        }

        public async Task<List<(ProyectoDTO Proyecto, double Puntuacion)>> ObtenerRankingPorVotacionAsync(int votacionId)
        {
            var votacion = await _votacionRepositorio.AsQueryable().Include(v => v.categoria).FirstOrDefaultAsync(v => v.votacionId == votacionId);
            if (votacion == null) return new List<(ProyectoDTO, double)>();

            var proyectosCategoria = await _proyectoRepositorio.AsQueryable()
                .Include(p => p.usuario)
                .Include(p => p.Categorias)
                .Where(p => p.Categorias.Any(c => c.categoriaId == votacion.categoria.categoriaId) &&
                    _inscripcionRepositorio.AsQueryable().Any(i => i.usuarioId == p.usuarioId && i.eventoId == p.eventoId && i.verificado))
                .ToListAsync();

            var votosVotacion = await _votoRepositorio.AsQueryable()
                .Include(v => v.proyecto)
                .Include(v => v.votacion)
                .Where(v => v.votacion.votacionId == votacionId)
                .ToListAsync();

            var ranking = proyectosCategoria.Select(p =>
            {
                var votosProyecto = votosVotacion.Where(v => v.proyecto != null && v.proyecto.proyectoId == p.proyectoId).ToList();
                double puntuacion = votosProyecto.Sum(v => v.puntuacionFinal);
                if (votacion.modoVotacion == 2 && votosProyecto.Any())
                    puntuacion /= votosProyecto.Count;
                return (p.MapearAProyectoDTO(), puntuacion);
            })
            .OrderByDescending(x => x.puntuacion)
            .ToList();

            if (await ExisteRankingManualAsync(votacionId))
            {
                var rankingManual = await ObtenerRankingManualPorVotacionAsync(votacionId);
                var rankingDict = ranking.ToDictionary(r => r.Item1.proyectoId, r => r);
                ranking = rankingManual
                    .Select(rm => rankingDict.GetValueOrDefault(rm.ProyectoId))
                    .Where(r => r.Item1 != null)
                    .ToList();
            }

            return ranking;
        }

        public async Task<bool> ExisteRankingManualAsync(int votacionId)
        {
            return await _rankingManualRepositorio.AsQueryable()
                .AnyAsync(r => r.votacionId == votacionId);
        }

        public async Task EliminarRankingManualAsync(int votacionId)
        {
            var votacion = await _votacionRepositorio.GetByIdAsync(votacionId);
            if (votacion == null)
                throw new KeyNotFoundException($"La votación con ID {votacionId} no existe.");

            if (_usuarioLogueado == null)
                throw new UnauthorizedAccessException("No hay ningún usuario logueado.");

            var inscripcion = await _inscripcionRepositorio.AsQueryable()
                .FirstOrDefaultAsync(i => i.usuarioId == _usuarioLogueado.usuarioId &&
                                         i.eventoId == votacion.categoria.eventoId);

            if (inscripcion == null || inscripcion.rol != Rol.Jurado)
                throw new UnauthorizedAccessException("Solo los usuarios inscritos como Jurado pueden eliminar el ranking manual.");

            var rankings = await _rankingManualRepositorio.AsQueryable()
                .Where(r => r.votacionId == votacionId)
                .ToListAsync();

            foreach (var ranking in rankings)
                await _rankingManualRepositorio.DeleteAsync(ranking.rankingManualId);

            await _uow.SaveChangesAsync();

            await _sujetoPresentacion.NotificarAsync("RankingManualActualizado", votacionId);
        }

        #endregion

        #region Gestión de roles administrativos
        public async Task AñadirJuradoAsync(UsuarioDTO usuario, EventoDTO evento)
        {
            await EnviarNotificacionGeneralUsuarioAsync(usuario.usuarioId,
                $"Ha sido invitado como jurado al evento {evento.nombre}\nPara inscribirse, introduzca la contraseña: {evento.contraJurado}");

            await _sujetoPresentacion.NotificarAsync("RolCambiado", usuario.usuarioId);
        }

        public async Task AñadirAdministradorAsync(UsuarioDTO usuario, EventoDTO evento)
        {
            await EnviarNotificacionGeneralUsuarioAsync(usuario.usuarioId,
                $"Ha sido invitado como administrador al evento {evento.nombre}\nPara inscribirse, introduzca la contraseña: {evento.contraAdmin}");

            await _sujetoPresentacion.NotificarAsync("RolCambiado", usuario.usuarioId);
        }

        public async Task EliminarInscripcionAsync(InscripcionDTO inscripcion)
        {
            if (inscripcion == null)
                throw new ArgumentNullException(nameof(inscripcion));

            var entidad = await _inscripcionRepositorio.GetByIdAsync(inscripcion.inscripcionId);
            if (entidad == null)
                throw new KeyNotFoundException($"La inscripción con ID {inscripcion.inscripcionId} no existe.");

            await _inscripcionRepositorio.DeleteAsync(inscripcion.inscripcionId);
            await _uow.SaveChangesAsync();
        }
        #endregion
    }
}
