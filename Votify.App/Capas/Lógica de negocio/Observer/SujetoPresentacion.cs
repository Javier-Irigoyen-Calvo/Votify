namespace Votify.Capas.Lógica_de_negocio.Observer
{
    public class SujetoPresentacion : ISujetoPresentacion
    {
        private readonly List<IObservadorPresentacion> _observadores = new();

        public void Suscribir(IObservadorPresentacion observador)
        {
            if (!_observadores.Contains(observador))
            {
                _observadores.Add(observador);
            }
        }

        public void Desuscribir(IObservadorPresentacion observador)
        {
            _observadores.Remove(observador);
        }

        public async Task NotificarAsync(string tipoEvento, int? parametro)
        {
            Console.WriteLine($"[OBSERVER] Evento disparado: {tipoEvento} con parámetro {parametro}");
            foreach (var observador in _observadores)
            {
                await observador.ActualizarAsync(tipoEvento, parametro);
            }
        }
    }
}
