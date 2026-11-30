using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Presentación.DTO
{
    public sealed record SolicitudVotoDTO(
        ProyectoDTO Proyecto,
        int Puntuacion,
        InscripcionDTO Inscripcion,
        UsuarioDTO Votante,
        VotacionDTO Votacion,
        bool EsAnonimo,
        string Comentario,
        List<DimensionValorDTO>? DimensionesValor = null);
}