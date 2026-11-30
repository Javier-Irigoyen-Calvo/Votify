namespace Votify.Capas.Lógica_de_negocio.Proxy
{
    public interface IGestionArchivos
    {
        Task<(string Url, string NombreUnico, long TamanoBytes)> SubirArchivoAsync(Stream archivoStream, string nombreArchivo, string bucket);
        Task EliminarArchivoAsync(string nombreUnicoArchivo, string bucket);
        Task<string> ObtenerUrlArchivoAsync(string nombreUnicoArchivo, string bucket);
    }
}
