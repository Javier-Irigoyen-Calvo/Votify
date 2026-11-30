using System.ComponentModel.DataAnnotations;
using Votify.Capas.Lógica_de_negocio.Strategy;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Voto
    {
        public Voto()
        {
            this.proyecto = null!;
            this.inscripcion = null!;
            this.esAnonimo = true;
            this.puntuacion = 1;
            this.comentario = "";
            this.DimensionesValor = new List<DimensionValor>();
        }

        public Voto(Proyecto proyecto, int puntuacion, Inscripcion inscripcion, Usuario votante, Votacion votacion, Boolean esAnonimo, string comentario, List<DimensionValor>? dimensionesValor)
        {
            this.proyecto = proyecto;
            this.puntuacion = puntuacion;
            this.inscripcion = inscripcion;
            this.votante = votante;
            this.votacion = votacion;
            this.esAnonimo = esAnonimo;
            this.comentario = comentario;
            this.DimensionesValor = dimensionesValor ?? new List<DimensionValor>();
        }

        public VotoDTO MapearAVotoDTO()
        {
            return new VotoDTO
            {
                votoId = this.votoId,
                puntuacion = this.puntuacion,
                puntuacionFinal = this.puntuacionFinal,
                esAnonimo = this.esAnonimo,
                comentario = this.comentario,
                proyecto = this.proyecto?.MapearAProyectoDTO(),
                votante = this.votante?.MapearAUsuarioDTO(false, false),
                votacion = this.votacion?.MapearAVotacionDTO(),
                inscripcion = this.inscripcion?.MapearAInscripcionDTO(),
                DimensionesValor = (this.DimensionesValor ?? new List<DimensionValor>())
                    .Select(d => new DimensionValorDTO
                    {
                        nombre = d.nombre,
                        peso = d.peso,
                        valor = d.valor,
                        comentarioDimensionValor = d.comentarioDimensionValor
                    }).ToList()
            };
        }

        public void ProcesarVoto(IEstrategiaVoto estrategia)
        {
            estrategia.Validar(this);
            this.puntuacionFinal = estrategia.CalcularPuntuacion(this);
        }
    }
}
