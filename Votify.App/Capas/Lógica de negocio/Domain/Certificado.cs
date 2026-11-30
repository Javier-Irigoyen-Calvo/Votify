using System;
using Votify.Capas.Presentación.DTO;
namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Certificado
    {
        public Certificado()
        {
        }
        public CertificadoDTO MapearACertificadoDTO()
        {
            return new CertificadoDTO
            {
                CertificadoId = this.CertificadoId,
                Tipo = this.Tipo,
                NombreParticipante = this.NombreParticipante,
                NombreEvento = this.NombreEvento,
                FechaEmision = this.FechaEmision,
                CodigoVerificacion = this.CodigoVerificacion,
                UsuarioId = this.UsuarioId,
                EventoId = this.EventoId,
                PremioId = this.PremioId,
                Posicion = this.Posicion,
                Titulo = this.Titulo,
                Subtitulo = this.Subtitulo,
                TextoPrincipal = this.TextoPrincipal,
                ArchivoPdf = this.ArchivoPdf,
                FechaInicio = this.FechaInicio,
                FechaFin = this.FechaFin
            };
        }
    }
}