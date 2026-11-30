using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public abstract partial class EventoCreator
    {
        public abstract Evento Crear(string nombre);
        public abstract Evento Crear(String nombre, string descripcion, DateTime fechaHoraI, DateTime fechaHoraF, int maxParticipantes, string contraAdmin, string contraJurado);
    }
}
