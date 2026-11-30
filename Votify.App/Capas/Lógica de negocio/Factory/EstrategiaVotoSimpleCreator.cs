using Votify.Capas.Lógica_de_negocio.Strategy;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public class EstrategiaVotoSimpleCreator : EstrategiaVotoCreator
    {
        public override IEstrategiaVoto Crear()
        {
            return new EstrategiaVotoSimple();
        }
    }
}
