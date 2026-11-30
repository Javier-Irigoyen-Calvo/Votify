using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Strategy
{
    public class EstrategiaVotoPuntuacion : IEstrategiaVoto
    {
        public string Nombre => "Voto por Puntuación";

        public void Validar(Voto voto)
        {
            if (voto.puntuacion < 0)
            {
                throw new ArgumentOutOfRangeException("La puntuación debe ser mayor o igual a 0.");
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
