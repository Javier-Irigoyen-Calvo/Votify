namespace Votify.Capas.Lógica_de_negocio.Observer
{
   
   
    public interface IObservadorVotacion
    {
       
        Task ActualizarAsync(int votacionId, string tipoEvento, string nombreVotacion);
    }
}
