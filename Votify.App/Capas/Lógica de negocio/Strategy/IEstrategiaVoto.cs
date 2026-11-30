using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Strategy
{
    public interface IEstrategiaVoto
    {
        /// Valida si los datos del voto son correctos para este modo de votación.
        void Validar(Voto voto);

        /// Calcula la puntuación final del voto, aplicando pesos según el rol si es necesario.
        double CalcularPuntuacion(Voto voto);

        /// Nombre descriptivo del modo de votación.
        string Nombre { get; }
    }
}
