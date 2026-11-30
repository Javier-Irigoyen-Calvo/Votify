namespace Votify.Capas.Lógica_de_negocio.Adapter
{
    public interface IGeneradorIA
    {
        Task<string> AnalizarFeedbackAsync(string prompt);
    }
}