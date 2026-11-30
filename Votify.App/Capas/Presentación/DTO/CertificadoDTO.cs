using System;
using Votify.Capas.Lógica_de_negocio.Domain;
namespace Votify.Capas.Presentación.DTO
{
    public class CertificadoDTO
    {
        public int CertificadoId { get; set; }
        public TipoCertificado Tipo { get; set; }
        public string NombreParticipante { get; set; }
        public string NombreEvento { get; set; }
        public DateTime FechaEmision { get; set; }
        public string CodigoVerificacion { get; set; }

        public int UsuarioId { get; set; }
        public int EventoId { get; set; }
        public int? PremioId { get; set; }
        public int? Posicion { get; set; }
        public string? Titulo { get; set; }
        public string? Subtitulo { get; set; }
        public string? TextoPrincipal { get; set; }
        public byte[]? ArchivoPdf { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        // Métodos útiles para la vista
        public bool EsDePremio()
        {
            return Tipo == TipoCertificado.Premio;
        }
        public string ObtenerRangoFechas()
        {
            if (FechaInicio == null || FechaFin == null) return FechaEmision.ToString("d 'de' MMMM 'de' yyyy");
            var inicio = FechaInicio.Value;
            var fin = FechaFin.Value;
            if (inicio.Year == fin.Year && inicio.Month == fin.Month)
                return $"{inicio.Day} - {fin.Day} de {fin.ToString("MMMM")} de {fin.Year}";
            if (inicio.Year == fin.Year)
                return $"{inicio.Day} de {inicio.ToString("MMMM")} - {fin.Day} de {fin.ToString("MMMM")} de {fin.Year}";
            return $"{inicio.ToString("d MMM yyyy")} - {fin.ToString("d MMM yyyy")}";
        }
        public string ObtenerNombreArchivoGenerado()
        {
            string nombreLimpio = NombreEvento?.Replace(" ", "_") ?? "Evento";
            string tipo = EsDePremio() ? "Premio" : "Participacion";
            return $"Certificado_{tipo}_{nombreLimpio}.pdf";
        }
        public string ObtenerBase64Pdf()
        {
            if (ArchivoPdf == null || ArchivoPdf.Length == 0) return string.Empty;
            return Convert.ToBase64String(ArchivoPdf);
        }
    }
}