using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Lógica_de_negocio.Proxy;
using Xunit;

namespace Pruebas
{
    public class PruebasProxyGestionArchivos
    {
        [Fact]
        public async Task SubirArchivoAsync_ConParticipante_DelegaEnGestionReal()
        {
            var gestionReal = new GestionArchivosFake();
            var proxy = new GestionArchivosProxy(gestionReal, Rol.Participante, esPropietario: false);

            var resultado = await proxy.SubirArchivoAsync(new MemoryStream([1, 2, 3]), "memoria.pdf", "proyectos");

            Assert.Equal(("https://archivos.test/memoria.pdf", "memoria.pdf-unico", 3L), resultado);
            Assert.Equal(1, gestionReal.Subidas);
        }

        [Theory]
        [InlineData(Rol.Administrador)]
        [InlineData(Rol.Jurado)]
        [InlineData(Rol.Espectador)]
        public async Task SubirArchivoAsync_ConRolNoParticipante_LanzaExcepcionYNoDelega(Rol rol)
        {
            var gestionReal = new GestionArchivosFake();
            var proxy = new GestionArchivosProxy(gestionReal, rol, esPropietario: true);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                proxy.SubirArchivoAsync(new MemoryStream([1]), "acta.pdf", "proyectos"));

            Assert.Equal(0, gestionReal.Subidas);
        }

        [Theory]
        [InlineData(Rol.Administrador, false)]
        [InlineData(Rol.Participante, true)]
        public async Task EliminarArchivoAsync_ConPermisos_DelegaEnGestionReal(Rol rol, bool esPropietario)
        {
            var gestionReal = new GestionArchivosFake();
            var proxy = new GestionArchivosProxy(gestionReal, rol, esPropietario);

            await proxy.EliminarArchivoAsync("archivo-unico", "proyectos");

            Assert.Equal(1, gestionReal.Eliminaciones);
            Assert.Equal("archivo-unico", gestionReal.UltimoNombreEliminado);
        }

        [Theory]
        [InlineData(Rol.Participante, false)]
        [InlineData(Rol.Jurado, true)]
        [InlineData(Rol.Espectador, true)]
        public async Task EliminarArchivoAsync_SinPermisos_LanzaExcepcionYNoDelega(Rol rol, bool esPropietario)
        {
            var gestionReal = new GestionArchivosFake();
            var proxy = new GestionArchivosProxy(gestionReal, rol, esPropietario);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                proxy.EliminarArchivoAsync("archivo-unico", "proyectos"));

            Assert.Equal(0, gestionReal.Eliminaciones);
        }

        [Fact]
        public async Task ObtenerUrlArchivoAsync_CualquierRol_DelegaEnGestionReal()
        {
            var gestionReal = new GestionArchivosFake();
            var proxy = new GestionArchivosProxy(gestionReal, Rol.Espectador, esPropietario: false);

            string url = await proxy.ObtenerUrlArchivoAsync("demo.pdf", "proyectos");

            Assert.Equal("https://archivos.test/demo.pdf", url);
            Assert.Equal(1, gestionReal.ConsultasUrl);
        }

        private sealed class GestionArchivosFake : IGestionArchivos
        {
            public int Subidas { get; private set; }
            public int Eliminaciones { get; private set; }
            public int ConsultasUrl { get; private set; }
            public string? UltimoNombreEliminado { get; private set; }

            public Task<(string Url, string NombreUnico, long TamanoBytes)> SubirArchivoAsync(
                Stream archivoStream,
                string nombreArchivo,
                string bucket)
            {
                Subidas++;
                return Task.FromResult(($"https://archivos.test/{nombreArchivo}", $"{nombreArchivo}-unico", archivoStream.Length));
            }

            public Task EliminarArchivoAsync(string nombreUnicoArchivo, string bucket)
            {
                Eliminaciones++;
                UltimoNombreEliminado = nombreUnicoArchivo;
                return Task.CompletedTask;
            }

            public Task<string> ObtenerUrlArchivoAsync(string nombreUnicoArchivo, string bucket)
            {
                ConsultasUrl++;
                return Task.FromResult($"https://archivos.test/{nombreUnicoArchivo}");
            }
        }
    }
}