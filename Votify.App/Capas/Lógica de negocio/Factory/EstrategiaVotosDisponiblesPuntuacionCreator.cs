using Votify.Capas.Lógica_de_negocio.Strategy;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public class EstrategiaVotosDisponiblesPuntuacionCreator : EstrategiaVotosDisponiblesCreator
    {
        public override IEstrategiaVotosDisponibles Crear()
        {
            return new EstrategiaVotosDisponiblesPuntuacion();
        }
    }
}