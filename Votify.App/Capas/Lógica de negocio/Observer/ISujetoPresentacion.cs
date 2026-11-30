namespace Votify.Capas.Lógica_de_negocio.Observer
{
    public interface ISujetoPresentacion
    {
        void Suscribir(IObservadorPresentacion observador);
        void Desuscribir(IObservadorPresentacion observador);
        Task NotificarAsync(string tipoEvento, int? parametro);
    }
}
