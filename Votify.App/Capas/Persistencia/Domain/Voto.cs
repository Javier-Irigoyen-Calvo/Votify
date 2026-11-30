using System.ComponentModel.DataAnnotations;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Voto
    {
        [Key]
        public int votoId { get; set; }
        public virtual Proyecto proyecto { get; set; }
        public int puntuacion { get; set; }
        public double puntuacionFinal { get; set; }
        public Boolean esAnonimo { get; set; }
        public virtual Usuario votante { get; set; }
        public virtual Votacion votacion { get; set; }
        public virtual Inscripcion inscripcion { get; set; }
        public string comentario { get; set; }
        public List<DimensionValor>? DimensionesValor { get; set; }
    }
}
