using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Strategy
{
    public class EstrategiaVotoSimple : IEstrategiaVoto
    {
        public string Nombre => "Voto Simple";

        public void Validar(Voto voto)
        {
            if (voto.puntuacion != 1)
            {
                throw new ArgumentException("En el modo de voto simple, la puntuación debe ser 1.");
            }
        }

        public double CalcularPuntuacion(Voto voto)
        {
            if (voto.inscripcion != null && voto.inscripcion.rol == Rol.Jurado)
            {
                return voto.puntuacion * 1.5;
            }
            return voto.puntuacion;
        }
    }
}
