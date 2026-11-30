using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Votacion
    {
        public int votacionId { get; set; }
        public string nombre { get; set; }
        public Categoria categoria { get; set; }
        public int modoVotacion { get; set; }
        public int plantillaBaremosAsignada { get; set; }
        public int tipoJurado { get; set; }
        public int votosTotales { get; set; }
        public Boolean comentarios { get; set; }
        public Boolean comentariosObligatorios { get; set; }
        public Boolean votosAnonimos { get; set; }
        public Boolean autovoto { get; set; }
        public Boolean pausada { get; set; }
        public DateTime fechaHoraInicio { get; set; }
        public DateTime fechaHoraFin { get; set; }
        public int puntosMaximos { get; set; }
        public virtual ICollection<Premio> Premios { get; set; }
    }
}
