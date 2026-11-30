using System.ComponentModel.DataAnnotations;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Usuario
    {
        

        public Usuario()
        {
            this.Proyectos = new List<Proyecto>();
            this.Premios = new List<Premio>();
        }

        public Usuario(string nombre, string email, string contrasenya)
        {
            this.nombre = nombre;
            this.email = email;
            this.contrasenya = contrasenya;
            this.Proyectos = new List<Proyecto>();
            this.Premios = new List<Premio>();
        }

        public UsuarioDTO MapearAUsuarioDTO(bool incluirProyectos = true, bool incluirPremios = true)
        {
            return new UsuarioDTO
            {
                usuarioId = this.usuarioId,
                nombre = this.nombre,
                email = this.email,
                contrasenya = this.contrasenya,
                urlImagenPerfil = this.urlImagenPerfil, 
                nombreUnicoImagenPerfil = this.nombreUnicoImagenPerfil,
                Proyectos = incluirProyectos
                    ? this.Proyectos.Select(p => p.MapearAProyectoDTO()).ToList()
                    : new List<ProyectoDTO>(),
                Premios = incluirPremios
                    ? this.Premios.Select(p => p.MapearAPremioDTO()).ToList()
                    : new List<PremioDTO>()
            };
        }
    }
}
