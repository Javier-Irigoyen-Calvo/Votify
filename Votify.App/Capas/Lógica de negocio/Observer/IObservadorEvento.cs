using System.Threading.Tasks;
using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Observer
{
    public interface IObservadorEvento
    {
        Task ActualizarAsync(int eventoId, string tipoEvento = "", string mensaje = "");
    }
}