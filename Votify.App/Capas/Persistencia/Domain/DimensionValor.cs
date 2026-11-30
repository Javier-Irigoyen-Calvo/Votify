using System.ComponentModel.DataAnnotations;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class DimensionValor
    {
        [Key]
        public int dimensionId { get; set; }
        public string nombre { get; set; }
        public double peso { get; set; }
        public int valor { get; set; }
        public string comentarioDimensionValor { get; set; }
        public List<Voto> Votos { get; set; } = new List<Voto>();
    }
}
