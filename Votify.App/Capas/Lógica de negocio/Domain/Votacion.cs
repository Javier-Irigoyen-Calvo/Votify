using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Votacion
    {
        public Votacion()
        {
            this.nombre = "";
            this.modoVotacion = 1;
            this.plantillaBaremosAsignada = 0;
            this.tipoJurado = 1;
            this.votosTotales = 3;
            this.comentarios = true;
            this.comentariosObligatorios = false;
            this.votosAnonimos = true;
            this.autovoto = false;
            this.pausada = false;
            this.puntosMaximos = 100;
        }
        public Votacion(string nombre, Categoria categoria, int modoVotacion, int plantillaBaremosAsignada, int tipoJurado, int votosTotales, Boolean votosAnonimos, Boolean comentarios, Boolean comentariosObligatorios, Boolean autovoto, Boolean pausada, DateTime fechaHoraInicio, DateTime fechaHoraFinal, int puntosMaximos)
        {
            this.nombre = nombre;
            this.categoria = categoria;
            this.modoVotacion = modoVotacion;
            this.plantillaBaremosAsignada = plantillaBaremosAsignada;
            this.tipoJurado = tipoJurado;
            this.votosTotales = votosTotales;
            this.comentarios = comentarios;
            this.comentariosObligatorios = comentariosObligatorios;
            this.votosAnonimos = votosAnonimos;
            this.autovoto = autovoto;
            this.fechaHoraInicio = fechaHoraInicio;
            this.fechaHoraFin = fechaHoraFinal;
            this.pausada = pausada;
            this.puntosMaximos = puntosMaximos;
        }

        public VotacionDTO MapearAVotacionDTO()
        {
            return new VotacionDTO
            {
                votacionId = this.votacionId,
                nombre = this.nombre,
                categoria = this.categoria != null
                    ? new CategoriaDTO { categoriaId = this.categoria.categoriaId, nombre = this.categoria.nombre }
                    : new CategoriaDTO { nombre = "Sin categoría" },
                modoVotacion = this.modoVotacion,
                votosTotales = this.votosTotales,
                votosAnonimos = this.votosAnonimos,
                pausada = this.pausada,
                fechaHoraInicio = this.fechaHoraInicio,
                fechaHoraFin = this.fechaHoraFin,
                puntosMaximos = this.puntosMaximos
            };
        }
    }
}
