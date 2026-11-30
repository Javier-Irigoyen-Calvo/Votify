using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Presentación.Servicio
{
    public interface IServicio //IServicio y Servicio representan la comunicación con la capa de presentación, como el DAL es para la de persistencia.
    {
        #region Login
        Task<int> LoginAsync(string email, string password);
        #endregion

        #region Logout
        Task LogoutAsync();
        #endregion

        #region Signin
        Task<int> SigninAsync(UsuarioDTO usuario);
        #endregion

        #region Creación y finalización de eventos
        Task<int> CrearEventoAsync(EventoDTO evento, int opcion);
        Task ActualizarEventoAsync(EventoDTO eventoDTO);
        Task EliminarEventoAsync(int eventoId);
        Task FinalizarEventoAsync(int eventoId);
        #endregion

        #region Certificados
        Task<List<CertificadoDTO>> ObtenerCertificadosPorUsuarioAsync(int usuarioId);
        #endregion

        #region Creación de proyectos
        Task<int> CrearProyectoAsync(ProyectoDTO proyecto, int eventoId, Stream archivoStream, string nombreArchivo);
        #endregion

        #region Creación de categorías
        Task<int> CrearCategoriaAsync(CategoriaDTO categoria, int eventoId);
        Task ActualizarCategoriaAsync(CategoriaDTO categoria);
        Task EliminarCategoriaAsync(int categoriaId);
        #endregion

        #region Asignar tipo baremo
        Task<int> AsignarBaremoAEventoAsync(int eventoId, int tipoBaremo);
        #endregion

        #region Votaciones
        Task<int> EmitirVotoAsync(SolicitudVotoDTO solicitud);
        Task<InscripcionDTO> RegistrarInscripcionAsync(InscripcionDTO dto);
        Task<int> ObtenerVotosDisponiblesAsync(int eventoId, int usuarioId, VotacionDTO votacion);
        Task<List<DimensionValorDTO>> ObtenerDimensionesPorPlantillaDeBaremosAsync(int plantillaSeleccionada);
        Task EliminarVotoAsync(int votoId);
        Task EliminarVotosDeVotacionAsync(int votacionId);

        #endregion

        #region Configuración de votación
        Task<int> CrearVotacionAsync(VotacionDTO votacion, int categoriaId);
        Task ActualizarVotacionAsync(VotacionDTO dto);
        Task CerrarVotacionAsync(int votacionId);
        Task ActualizarEstadoVotacionesMasivoAsync(List<int> votacionIds, string accion, EventoDTO evento);
        Task EliminarVotacionAsync(int votacionId);
        Task IncrementarVotosTotalesPorProyectoAsync(int proyectoId);
        #endregion

        #region Funciones generales
        Task<List<EventoDTO>> ObtenerEventosPredAsync();
        Task<EventoDTO> ObtenerEventoPorIdAsync(int id);
        Task<List<VotoDTO>> ObtenerVotosPorEventoAsync(int eventoId);
        Task<CategoriaDTO> ObtenerCategoriaPorIdAsync(int categoriaId);
        Task<List<CategoriaDTO>> ObtenerCategoriasPorEventoAsync(int eventoId);
        Task<List<VotacionDTO>> ObtenerVotacionesPorCategoriaAsync(int categoriaId);
        Task<List<VotacionDTO>> ObtenerVotacionesPorEventoAsync(int eventoId);
        Task<VotacionDTO> ObtenerVotacionPorIdAsync(int votacionId);
        Task<List<ProyectoDTO>> ObtenerProyectosVerificadosPorEventoAsync(int eventoId);
        Task<List<ProyectoDTO>> ObtenerProyectosPorEventoAsync(int eventoId);
        Task<List<ProyectoDTO>> ObtenerProyectosPorCategoriaAsync(int categoriaId);
        Task<ProyectoDTO> ObtenerProyectoPorIdAsync(int proyectoId);
        Task<ProyectoDataDTO> ObtenerDatosParaHojaRutaAsync(int proyectoId);
        Task ResetearBaseDeDatosAsync();
        Task<List<ProyectoDTO>> ObtenerProyectosPorUsuarioAsync(int usuarioId, int eventoId);
        Task<UsuarioDTO> ObtenerUsuarioLogeado();
        Task<List<EventoDTO>> ObtenerEventosAsync();
        Task<int> ObtenerTotalParticipantesPorEventoAsync(int eventoId);
        Task<int> ObtenerTotalVotosProyectoAsync(int proyectoId);
        Task<Dictionary<int, int>> ObtenerConteoTotalParticipantesPorEventosAsync(List<int> eventoIds);
        Task<Dictionary<int, int>> ObtenerConteoProyectosPorEventosAsync(List<int> eventoIds);
        Task<List<VotoDTO>> ObtenerVotosPorProyectosDeUsuarioAsync(int usuarioId);
        Task<List<DashboardContextoDTO>> ObtenerContextosDashboardAsync(int proyectoId);
        Task<DashboardParticipanteDTO> ObtenerDashboardParticipanteAsync(int proyectoId);
        Task<DashboardParticipanteDTO> ObtenerDashboardParticipanteAsync(int proyectoId, int categoriaId, int votacionId);
        Task<List<VotoDTO>> ObtenerVotosEmitidosPorUsuarioAsync(int usuarioId);
        Task<InscripcionDTO> ObtenerInscripcionUsuarioLogeadoPorEventoAsync(int eventoId);
        Task<List<UsuarioDTO>> ObtenerTodosUsuariosPorEventoAsync(int eventoId);
        #endregion

        #region Notificaciones
        Task<List<NotificacionDTO>> ObtenerNotificacionesAsync(int usuarioId);
        Task MarcarNotificacionComoLeidaAsync(int notificacionId);
        Task MarcarTodasNotificacionesComoLeidasAsync(int usuarioId);
        Task EliminarNotificacionAsync(int notificacionId);
        Task EliminarNotificacionesLeidasAsync(int usuarioId);
        Task GenerarNotificacionVotacionAsync(int votacionId, string tipo, string mensaje);
        Task EnviarNotificacionGeneralUsuarioAsync(int usuarioId, string mensaje, string tipo, int eventoId);
        Task<List<UsuarioDTO>> ObtenerUsuariosAsync();
        Task GenerarNotificacionEventoAsync(int eventoId, string tipo, string mensaje);

        #endregion

        #region Gestión de proyectos
        Task ActualizarProyectoAsync(ProyectoDTO proyecto);
        #endregion

        #region Proceso de inscripción
        Task<InscripcionDTO> ObtenerInscripcionPorUsuarioYEventoAsync(int usuarioId, int eventoId);
        Task<List<InscripcionDTO>> ObtenerInscripcionesUsuarioLogeadoAsync();
        Task<List<InscripcionDTO>> ObtenerInscripcionesPorEventoAsync(int eventoId);
        Task<int> CrearInscripcionAsync(InscripcionDTO dto);
        #endregion

        #region Gestión de usuarios
        Task<List<EventoDTO>> ObtenerEventosInscritos();
        Task ActualizarUsuarioAsync(UsuarioDTO usuario);
        Task<(string Url, string NombreUnico)> SubirImagenPerfilTemporalAsync(Stream archivoStream, string nombreArchivo);
        Task<string> SubirImagenPerfilAsync(Stream archivoStream, string nombreArchivo);
        Task EliminarImagenPerfilAsync();
        Task<List<UsuarioDTO>> ObtenerUsuariosNoVerificadosAsync(int eventoId);
        Task VerificarProyectoAsync(int usuarioId, int eventoId);
        #endregion

        #region Gestión de archivos
        Task<(string Url, string NombreUnico, long TamanoBytes)> SubirArchivoAsync(Stream archivoStream, string nombreArchivo, string bucket, int eventoId);
        Task EliminarArchivoAsync(string nombreUnicoArchivo, string bucket, int eventoId, bool esPortada);
        Task<string> ObtenerUrlArchivoAsync(string nombreUnicoArchivo, string bucket, int eventoId);
        Task<bool> EsPropietarioArchivoAsync(string nombreUnicoArchivo);
        Task GuardarArchivoProyectoAsync(ArchivoProyectoDTO archivoDTO);
        Task<List<ArchivoProyectoDTO>> ObtenerArchivosPorProyectoAsync(int proyectoId);
        #endregion

        #region Gestion de roles administrativos

        Task AñadirAdministradorAsync(UsuarioDTO usuario, EventoDTO evento);
        //Me planteo la posibilidad de añadir un EliminarAdministradorAsync, pero habria que distinguir entre el creador del evento y el resto de admins
        Task AñadirJuradoAsync(UsuarioDTO usuario, EventoDTO evento);
        Task EliminarInscripcionAsync(InscripcionDTO inscripcion);
        #endregion

        #region Ranking
        Task GuardarRankingManualAsync(int votacionId, List<(int ProyectoId, int Posicion)> posiciones);
        Task<List<(int ProyectoId, int Posicion)>> ObtenerRankingManualPorVotacionAsync(int votacionId);
        Task<List<(ProyectoDTO Proyecto, double Puntuacion)>> ObtenerRankingPorVotacionAsync(int votacionId);
        Task<bool> ExisteRankingManualAsync(int votacionId);
        Task EliminarRankingManualAsync(int votacionId);
        #endregion
    }
}
