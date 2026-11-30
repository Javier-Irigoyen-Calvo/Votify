namespace Votify.Capas.Lógica_de_negocio.Observer
{
    
    public interface ISujetoVotacion
    {
      
        void Suscribir(IObservadorVotacion observador);

       
        void Desuscribir(IObservadorVotacion observador);

        Task NotificarAsync(int votacionId, string tipoEvento, string nombreVotacion);
    }
}
