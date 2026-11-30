using Votify.Capas.Lógica_de_negocio.Strategy;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public class EstrategiaVotosDisponiblesBaremadoCreator : EstrategiaVotosDisponiblesCreator
    {
        public override IEstrategiaVotosDisponibles Crear()
        {
            return new EstrategiaVotosDisponiblesBaremado();
        }
    }
}