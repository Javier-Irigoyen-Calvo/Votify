using Votify.Capas.Lógica_de_negocio.Strategy;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public class EstrategiaDashboardPuntuacionCreator : EstrategiaDashboardCreator
    {
        public override IEstrategiaDashboard Crear()
        {
            return new EstrategiaDashboardPuntuacion();
        }
    }
}
