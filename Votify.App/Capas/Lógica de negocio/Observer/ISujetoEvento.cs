using System.Threading.Tasks;
using Votify.Capas.Lógica_de_negocio.Domain;
namespace Votify.Capas.Lógica_de_negocio.Observer
{
    public interface ISujetoEvento
    {
        void Suscribir(IObservadorEvento observador);
        void Desuscribir(IObservadorEvento observador);
        Task NotificarAsync(int eventoId, string tipoEvento = "", string mensaje = "");
    }
}