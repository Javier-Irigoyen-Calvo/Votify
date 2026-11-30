using Votify.Capas.Lógica_de_negocio.Strategy;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public abstract class EstrategiaVotoCreator
    {
        public abstract IEstrategiaVoto Crear();
    }
}
