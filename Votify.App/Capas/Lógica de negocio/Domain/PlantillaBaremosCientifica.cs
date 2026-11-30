namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public class PlantillaBaremosCientifica : PlantillaBaremos
    {
        public override List<DimensionValor> CrearDimensiones()
        {
            return new List<DimensionValor>
            {
                new DimensionValor("Rigor Científico", 0.3, 0, ""),
                new DimensionValor("Originalidad", 0.3, 0, ""),
                new DimensionValor("Impacto Potencial", 0.4, 0, "")
            };
        }
    }
}