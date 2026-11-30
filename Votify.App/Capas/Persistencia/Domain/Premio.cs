using System.ComponentModel.DataAnnotations.Schema;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Premio
    {
        public int premioId { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public virtual Usuario? ganador { get; set; }
        public virtual Votacion votacion { get; set; }
    }
}
