using System.ComponentModel.DataAnnotations;
using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Presentación.DTO
{
    public class VotoDTO
    {
        public int votoId { get; set; }
        [Required(ErrorMessage = "Un voto debe estar asignado a un proyecto.")]
        public virtual ProyectoDTO proyecto { get; set; }
        public int puntuacion { get; set; }
        public Boolean esAnonimo { get; set; }
        [Required(ErrorMessage = "Un voto debe estar asignado a un votante.")]
        public virtual UsuarioDTO votante { get; set; }
        public virtual VotacionDTO votacion { get; set; }
        public virtual InscripcionDTO inscripcion { get; set; }
        public virtual List<DimensionValorDTO>? DimensionesValor { get; set; }
        public string comentario { get; set; }
        public double puntuacionFinal { get; set; }
    }
}
