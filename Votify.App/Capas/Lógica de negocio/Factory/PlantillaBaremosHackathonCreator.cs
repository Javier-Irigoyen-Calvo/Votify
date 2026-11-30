using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public class PlantillaBaremosHackathonCreator : PlantillaBaremosCreator
    {
        public override PlantillaBaremos Crear()
        {
            return new PlantillaBaremosHackathon();
        }
    }
}