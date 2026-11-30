using System.ComponentModel.DataAnnotations;

namespace Votify.Capas.Presentación.DTO
{
    public class UsuarioDTO
    {
        public int usuarioId { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string nombre { get; set; }
        public string email { get; set; }
        public string contrasenya { get; set; }
        public virtual ICollection<ProyectoDTO> Proyectos { get; set; }
        public virtual ICollection<PremioDTO> Premios { get; set; }
        public string? urlImagenPerfil { get; set; }
        public string? nombreUnicoImagenPerfil { get; set; }
    }
}
