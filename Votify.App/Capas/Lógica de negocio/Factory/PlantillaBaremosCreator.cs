using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Factory
{
    public enum PlantillaBaremosId
    {
        Hackathon = 0,
        Cientifico = 1
    }

    public abstract class PlantillaBaremosCreator
    {
        public abstract PlantillaBaremos Crear();
    }
}