using Votify.Capas.Lógica_de_negocio.Strategy;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public class EstrategiaVotoPuntuacionCreator : EstrategiaVotoCreator
    {
        public override IEstrategiaVoto Crear()
        {
            return new EstrategiaVotoPuntuacion();
        }
    }
}
