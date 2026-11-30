namespace Votify.Capas.Lógica_de_negocio.Observer
{
    
    public class SujetoVotacion : ISujetoVotacion
    {
        private readonly List<IObservadorVotacion> _observadores = new List<IObservadorVotacion>();

        public void Suscribir(IObservadorVotacion observador)
        {
            if (!_observadores.Contains(observador))
            {
                _observadores.Add(observador);
            }
        }

        public void Desuscribir(IObservadorVotacion observador)
        {
            _observadores.Remove(observador);
        }

        public async Task NotificarAsync(int votacionId, string tipoEvento, string nombreVotacion)
        {
            foreach (var observador in _observadores)
            {
                await observador.ActualizarAsync(votacionId, tipoEvento, nombreVotacion);
            }
        }
    }
}
