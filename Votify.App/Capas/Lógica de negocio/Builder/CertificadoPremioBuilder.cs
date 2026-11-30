using System;
using Votify.Capas.Lógica_de_negocio.Domain;
namespace Votify.Capas.Lógica_de_negocio.Builder
{
    public class CertificadoPremioBuilder : ICertificadoBuilder
    {
        private Certificado _certificado = new Certificado();
        public void ConstruirDatosBase(Usuario participante, Evento evento)
        {
            _certificado.Tipo = TipoCertificado.Premio;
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
            _certificado.Titulo = "CERTIFICADO";
            _certificado.Subtitulo = "DE PREMIO";
            _certificado.TextoPrincipal = $"por su destacado desempeño y obtención del premio";
        }
        public void ConstruirDatosPremio(System.Collections.Generic.List<(Premio premio, int posicion)>? premiosGanados, string? nombreProyecto = null)
        {
            if (premiosGanados != null && premiosGanados.Count > 0)
            {
                var primerPremio = premiosGanados[0];
                _certificado.PremioId = primerPremio.premio.premioId;
                _certificado.Posicion = primerPremio.posicion;

                string conProyecto = !string.IsNullOrWhiteSpace(nombreProyecto) ? $" con el proyecto \"{nombreProyecto}\"" : "";

                if (premiosGanados.Count == 1)
                {
                    _certificado.TextoPrincipal =
                        $"por obtener el {primerPremio.posicion}º lugar{conProyecto} " +
                        FormatearUbicacionPremio(primerPremio.premio);
                }
                else
                {
                    var lineas = premiosGanados
                        .Select(p => $"• {p.posicion}º lugar {FormatearUbicacionPremio(p.premio)}")
                        .ToList();

                    _certificado.TextoPrincipal =
                        $"por obtener los siguientes reconocimientos{conProyecto}:\n" +
                        string.Join("\n", lineas);
                }
            }
        }
        public Certificado ObtenerCertificado()
        {
            return _certificado;
        }

        private static string FormatearUbicacionPremio(Premio premio)
        {
            var nombreVotacion = premio.votacion?.nombre ?? "votación principal";
            var nombreCategoria = premio.votacion?.categoria?.nombre ?? "categoría principal";
            return $"en la votación \"{nombreVotacion}\" de la categoría \"{nombreCategoria}\"";
        }
    }
}