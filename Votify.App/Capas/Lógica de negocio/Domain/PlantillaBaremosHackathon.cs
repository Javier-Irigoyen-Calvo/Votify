namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public class PlantillaBaremosHackathon : PlantillaBaremos
    {
        public override List<DimensionValor> CrearDimensiones()
        {
            return new List<DimensionValor>
            {
                new DimensionValor("Innovación", 0.3, 0, ""),
                new DimensionValor("Viabilidad", 0.3, 0, ""),
                new DimensionValor("Presentación", 0.4, 0, "")
            };
        }
    }
}