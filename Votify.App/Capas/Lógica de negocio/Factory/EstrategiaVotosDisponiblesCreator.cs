using Votify.Capas.Lógica_de_negocio.Strategy;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public abstract class EstrategiaVotosDisponiblesCreator
    {
        public abstract IEstrategiaVotosDisponibles Crear();
    }
}