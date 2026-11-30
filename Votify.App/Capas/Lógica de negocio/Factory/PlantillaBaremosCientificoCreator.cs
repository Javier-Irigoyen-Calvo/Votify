using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public class PlantillaBaremosCientificoCreator : PlantillaBaremosCreator
    {
        public override PlantillaBaremos Crear()
        {
            return new PlantillaBaremosCientifica();
        }
    }
}