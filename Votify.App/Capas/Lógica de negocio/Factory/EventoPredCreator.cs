using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public class EventoPredCreator : EventoCreator
    {
        public override EventoPred Crear(string nombre)
        {
            EventoPred evento = new EventoPred();
            evento.nombre = nombre;
            return evento;
        }
        public override EventoPred Crear(string nombre, string descripcion, DateTime fechaHoraI, DateTime fechaHoraF, int maxParticipantes, string contraAdmin, string contraJurado)
        {
            return new EventoPred(nombre, descripcion, fechaHoraI, fechaHoraF, maxParticipantes, contraAdmin, contraJurado);
        }
    }
}
