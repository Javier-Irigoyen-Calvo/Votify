using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Inscripcion
    {
        public Inscripcion()
        {
            this.rol = Rol.Espectador;
            this.usuario = null!;
            this.evento = null!;
        }

        public Inscripcion( Rol rol, Usuario usuario, Evento evento)
        {
            this.rol = rol;
            this.usuario = usuario;
            this.evento = evento;
            this.usuarioId = usuario.usuarioId;
            this.eventoId = evento.eventoId;
        }

        public InscripcionDTO MapearAInscripcionDTO()
        {
            return new InscripcionDTO
            {
                inscripcionId = this.inscripcionId,
                rol = (RolDTO)this.rol,
                usuarioId = this.usuarioId,
                eventoId = this.eventoId,
                verificado = this.verificado,
                usuario = this.usuario?.MapearAUsuarioDTO(),
                evento = this.evento?.MapearAEventoDTO()
            };
        }
    }
}
