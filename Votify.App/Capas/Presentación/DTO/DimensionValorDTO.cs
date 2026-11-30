using System.ComponentModel.DataAnnotations;

namespace Votify.Capas.Presentación.DTO
{
    public class DimensionValorDTO
    {
        public int dimensionValorId { get; set; }
        [Required(ErrorMessage = "El nombre de la dimensión es obligatorio")]
        public string nombre { get; set; }
        [Required(ErrorMessage = "El peso de la dimensión es obligatorio")]
        public double peso { get; set; }
        public int valor { get; set; }
        public string comentarioDimensionValor { get; set; }
        public List<VotoDTO> Votos { get; set; } = new List<VotoDTO>();
    }
}
