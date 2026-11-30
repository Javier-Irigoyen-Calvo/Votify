using Votify.Capas.Lógica_de_negocio.Strategy;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public abstract class EstrategiaDashboardCreator
    {
        public abstract IEstrategiaDashboard Crear();
    }
}
