using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class Premio
    {
        public Premio()
        {
            //Más de lo mismo, premio tiene parametros que no pueden ser nulos, por lo que hay que asignar valores por defecto
        }

        public Premio(int idPremio, string nombre, string descripcion, Votacion votacion, Usuario? ganador)
        {
            this.premioId = idPremio;
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.votacion = votacion;
            this.ganador = ganador;
        }

        public PremioDTO MapearAPremioDTO()
        {
            return new PremioDTO
            {
                premioId = this.premioId,
                nombre = this.nombre,
                descripcion = this.descripcion,
                votacion = this.votacion != null ? new VotacionDTO { votacionId = this.votacion.votacionId, nombre = this.votacion.nombre } : null,
                ganador = this.ganador?.MapearAUsuarioDTO(false, false)
            };
        }
    }
}
