using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Notificacion
    {

        public Notificacion() {}

        public Notificacion(int usuarioId, string mensaje, string tipo, int eventoId, int categoriaId) { 
            this.usuarioId = usuarioId;
            this.mensaje = mensaje; 
            this.tipo = tipo;
            this.fechaCreacion = DateTime.UtcNow;
            this.eventoId = eventoId > 0 ? eventoId : null;
            this.categoriaId = categoriaId > 0 ? categoriaId : null;
        }

        public NotificacionDTO MapearANotificacionDTO() {
            return new NotificacionDTO
            {
                notificacionId = this.notificacionId,
                usuarioId = this.usuarioId,
                mensaje = this.mensaje,
                tipo = this.tipo,
                fechaCreacion=this.fechaCreacion,
                leida = this.leida,
                eventoId = this.eventoId,
                categoriaId = this.categoriaId

            };
        
        }


        public void MarcarComoLeida() => leida = true;


    }
}
