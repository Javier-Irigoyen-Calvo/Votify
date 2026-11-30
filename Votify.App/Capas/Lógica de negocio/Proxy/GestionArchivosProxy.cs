using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Proxy
{
    public class GestionArchivosProxy : IGestionArchivos
    {
        private IGestionArchivos _gestionReal;
        private Rol _rolUsuario;
        private bool _esPropietario;

        public GestionArchivosProxy(IGestionArchivos gestionReal, Rol rolUsuario, bool esPropietario)
        {
            _gestionReal = gestionReal;
            _rolUsuario = rolUsuario;
            _esPropietario = esPropietario;
        }

        public Task<(string Url, string NombreUnico, long TamanoBytes)> SubirArchivoAsync(Stream archivoStream, string nombreArchivo, string bucket)
        {
            if (_rolUsuario == Rol.Participante)
                return _gestionReal.SubirArchivoAsync(archivoStream, nombreArchivo, bucket);

            throw new UnauthorizedAccessException("No tienes permisos para subir archivos.");
        }

        public Task EliminarArchivoAsync(string nombreUnicoArchivo, string bucket)
        {
            if (_rolUsuario == Rol.Administrador || (_rolUsuario == Rol.Participante && _esPropietario))
                return _gestionReal.EliminarArchivoAsync(nombreUnicoArchivo, bucket);

            throw new UnauthorizedAccessException("No tienes permisos para eliminar archivos.");
        }

        public Task<string> ObtenerUrlArchivoAsync(string nombreUnicoArchivo, string bucket)
        {
            return _gestionReal.ObtenerUrlArchivoAsync(nombreUnicoArchivo, bucket);
        }
    }
}
