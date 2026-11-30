using System.Collections.Generic;
using System.Threading.Tasks;
using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Observer
{
    public class SujetoEvento : ISujetoEvento
    {
        private readonly List<IObservadorEvento> _observadores = new List<IObservadorEvento>();

        public void Suscribir(IObservadorEvento observador)
        {
            if (!_observadores.Contains(observador))
            {
                _observadores.Add(observador);
            }
        }

        public void Desuscribir(IObservadorEvento observador)
        {
            _observadores.Remove(observador);
        }

        public async Task NotificarAsync(int eventoId, string tipoEvento = "", string mensaje = "")
        {
            foreach (var observador in _observadores)
            {
                await observador.ActualizarAsync(eventoId, tipoEvento, mensaje);
            }
        }
    }
}