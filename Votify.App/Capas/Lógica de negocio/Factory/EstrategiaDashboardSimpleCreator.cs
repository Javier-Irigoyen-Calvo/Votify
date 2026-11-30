using Votify.Capas.Lógica_de_negocio.Strategy;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public class EstrategiaDashboardSimpleCreator : EstrategiaDashboardCreator
    {
        public override IEstrategiaDashboard Crear()
        {
            return new EstrategiaDashboardSimple();
        }
    }
}
