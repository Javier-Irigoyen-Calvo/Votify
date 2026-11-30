using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Certificado
    {
        [Key]
        public int CertificadoId { get; set; }

        [Required]
        public TipoCertificado Tipo { get; set; }

        [Required]
        public string NombreParticipante { get; set; }

        [Required]
        public string NombreEvento { get; set; }

        [Required]
        public DateTime FechaEmision { get; set; }

        [Required]
        public string CodigoVerificacion { get; set; }

        // Relaciones
        public int UsuarioId { get; set; }
        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }

        public int EventoId { get; set; }
        [ForeignKey("EventoId")]
        public Evento? Evento { get; set; }

        // Datos específicos de premios
        public int? PremioId { get; set; }
        [ForeignKey("PremioId")]
        public Premio? Premio { get; set; }

        public int? Posicion { get; set; }

        // Campos textuales configurables por el Builder
        public string? Titulo { get; set; }
        public string? Subtitulo { get; set; }
        public string? TextoPrincipal { get; set; }

        // El PDF generado guardado como arreglo de bytes en BD
        public byte[]? ArchivoPdf { get; set; }

        [NotMapped]
        public DateTime? FechaInicio { get; set; }

        [NotMapped]
        public DateTime? FechaFin { get; set; }
    }
}