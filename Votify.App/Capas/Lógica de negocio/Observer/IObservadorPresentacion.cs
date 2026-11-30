namespace Votify.Capas.Lógica_de_negocio.Observer
{
    public interface IObservadorPresentacion
    {
        Task ActualizarAsync(string tipoEvento, int? parametro);
    }
}
