using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Strategy
{
    public class EstrategiaVotoBaremado : IEstrategiaVoto
    {
        public string Nombre => "Voto Baremado";

        public void Validar(Voto voto)
        {
            if (voto.DimensionesValor == null || !voto.DimensionesValor.Any())
            {
                throw new ArgumentException("El voto baremado requiere valores para las dimensiones.");
            }
        }

        public double CalcularPuntuacion(Voto voto)
        {
            // Suma de dimensiones ponderadas. No aplicamos multiplicador de rol 
            // porque el baremo ya es una evaluación técnica de experto.
            return voto.DimensionesValor.Sum(dv => dv.ValorPonderado());
        }
    }
}
