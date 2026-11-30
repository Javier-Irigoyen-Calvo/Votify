using System.ComponentModel.DataAnnotations;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Usuario
    {
        [Key]
        public int usuarioId { get; set; }
        public string nombre { get; set; }
        public string email { get; set; }
        public string contrasenya { get; set; }
        public virtual ICollection<Proyecto> Proyectos { get; set; }
        public virtual ICollection <Premio> Premios { get; set; }
        public string? urlImagenPerfil { get; set; }
        public string? nombreUnicoImagenPerfil { get; set; }
    }
}
