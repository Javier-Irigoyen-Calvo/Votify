using Votify.Capas.Lógica_de_negocio.Strategy;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public class EstrategiaDashboardBaremadoCreator : EstrategiaDashboardCreator
    {
        public override IEstrategiaDashboard Crear()
        {
            return new EstrategiaDashboardBaremado();
        }
    }
}
