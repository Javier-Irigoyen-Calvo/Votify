using Supabase;

namespace Votify.Capas.Lógica_de_negocio.Proxy
{
    public class GestionArchivosReal : IGestionArchivos
    {
        private readonly Supabase.Client _supabaseClient;
        public GestionArchivosReal(Supabase.Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        public async Task<(string Url, string NombreUnico, long TamanoBytes)> SubirArchivoAsync(Stream archivoStream, string nombreArchivo, string bucket)
        {
            string extension = Path.GetExtension(nombreArchivo);
            string nombreUnico = $"{Guid.NewGuid()}{extension}";

            // Convertir a bytes
            using var ms = new MemoryStream();
            await archivoStream.CopyToAsync(ms);
            var bytes = ms.ToArray();

            // Subir a Supabase
            await _supabaseClient.Storage
                .From(bucket)
                .Upload(bytes, nombreUnico);

            // Obtener la URL pública
            string url = _supabaseClient.Storage
                .From(bucket)
                .GetPublicUrl(nombreUnico);

            return (url, nombreUnico, bytes.Length);
        }

        public async Task EliminarArchivoAsync(string nombreUnicoArchivo, string bucket)
        {
            await _supabaseClient.Storage
                .From(bucket)
                .Remove(nombreUnicoArchivo);
        }

        public Task<string> ObtenerUrlArchivoAsync(string nombreUnicoArchivo, string bucket)
        {
            var urlArchivo = _supabaseClient.Storage
                .From(bucket)
                .GetPublicUrl(nombreUnicoArchivo);
            return Task.FromResult(urlArchivo);
        }
    }
}
