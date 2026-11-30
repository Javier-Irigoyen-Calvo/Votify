using System;
using Votify.Capas.Lógica_de_negocio.Domain;
namespace Votify.Capas.Lógica_de_negocio.Builder
{
    public class CertificadoParticipacionBuilder : ICertificadoBuilder
    {
        private Certificado _certificado = new Certificado();
        public void ConstruirDatosBase(Usuario participante, Evento evento)
        {
            _certificado.Tipo = TipoCertificado.Participacion;
            _certificado.NombreParticipante = participante.nombre;
            _certificado.UsuarioId = participante.usuarioId;
            _certificado.NombreEvento = evento is EventoPred pred ? pred.nombre : $"Evento #{evento.eventoId}";
            _certificado.EventoId = evento.eventoId;
            _certificado.FechaEmision = DateTime.UtcNow;
            _certificado.FechaInicio = evento.fechaHoraInicio;
            _certificado.FechaFin = evento.fechaHoraFin;
            _certificado.CodigoVerificacion = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        }
        public void ConstruirTextos(string? nombreProyecto = null)
        {
            _certificado.Titulo = "DIPLOMA";
            _certificado.Subtitulo = "PARTICIPACIÓN";
            if (!string.IsNullOrWhiteSpace(nombreProyecto))
                _certificado.TextoPrincipal = $"por su participación con el proyecto \"{nombreProyecto}\" en el evento";
            else
                _certificado.TextoPrincipal = $"por su participación en el evento";
        }
        public void ConstruirDatosPremio(System.Collections.Generic.List<(Premio premio, int posicion)>? premios, string? nombreProyecto = null)
        {
            // Un certificado de participación puro no tiene premio asociado
        }
        public Certificado ObtenerCertificado()
        {
            return _certificado;
        }
    }
}
