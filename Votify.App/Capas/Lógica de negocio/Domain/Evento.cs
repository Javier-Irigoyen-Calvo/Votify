using System.ComponentModel.DataAnnotations;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public abstract partial class Evento
    {
        public abstract string ModalidadEvento();

        public EventoDTO MapearAEventoDTO ()
        {
            return this switch 
            { 
                EventoPred pred => new EventoPredDTO 
                { 
                    eventoId = pred.eventoId, 
                    nombre = pred.nombre, 
                    descripcion = pred.descripcion,
                    PlantillaBaremoAsignada = pred.PlantillaBaremoAsignada,
                    maxParticipantes = pred.maxParticipantes, 
                    fechaHoraInicio = pred.fechaHoraInicio, 
                    fechaHoraFin = pred.fechaHoraFin,
                    Categorias = pred.Categorias,
                    contraAdmin = pred.contraAdmin,
                    contraJurado = pred.contraJurado,
                    estadoFinalizado = pred.estadoFinalizado,
                    notificaciones = pred.notificaciones
                },
                _ => throw new ArgumentException("Tipo de evento no soportado", this.GetType().Name)
            };
        }
    }
}
