using Votify.Capas.Lógica_de_negocio.Builder;
using Votify.Capas.Lógica_de_negocio.Domain;
using Xunit;

namespace Pruebas
{
    public class PruebasBuilderCertificados
    {
        private static Usuario CrearUsuario()
        {
            return new Usuario("Ana Lopez", "ana@test.com", "secreta")
            {
                usuarioId = 7
            };
        }

        private static EventoPred CrearEvento()
        {
            return new EventoPred(
                "Hackathon Sostenible",
                "Evento de proyectos sostenibles",
                new DateTime(2026, 5, 1, 9, 0, 0),
                new DateTime(2026, 5, 2, 18, 0, 0),
                40,
                "admin",
                "jurado")
            {
                eventoId = 11
            };
        }

        private static Premio CrearPremio(int id, string nombreVotacion, string nombreCategoria)
        {
            var categoria = new Categoria { categoriaId = id, nombre = nombreCategoria };
            var votacion = new Votacion { votacionId = id, nombre = nombreVotacion, categoria = categoria };

            return new Premio(id, $"Premio {id}", "Reconocimiento", votacion, CrearUsuario());
        }

        [Fact]
        public void Director_ConBuilderParticipacion_ConstruyeCertificadoBaseYTextos()
        {
            var director = new DirectorCertificados();
            var usuario = CrearUsuario();
            var evento = CrearEvento();

            Certificado certificado = director.Construir(
                new CertificadoParticipacionBuilder(),
                usuario,
                evento,
                nombreProyecto: "EcoApp");

            Assert.Equal(TipoCertificado.Participacion, certificado.Tipo);
            Assert.Equal("Ana Lopez", certificado.NombreParticipante);
            Assert.Equal(7, certificado.UsuarioId);
            Assert.Equal("Hackathon Sostenible", certificado.NombreEvento);
            Assert.Equal(11, certificado.EventoId);
            Assert.Equal(evento.fechaHoraInicio, certificado.FechaInicio);
            Assert.Equal(evento.fechaHoraFin, certificado.FechaFin);
            Assert.Equal("DIPLOMA", certificado.Titulo);
            Assert.Contains("EcoApp", certificado.TextoPrincipal);
            Assert.Null(certificado.PremioId);
            Assert.Matches("^[A-Z0-9]{8}$", certificado.CodigoVerificacion);
        }

        [Fact]
        public void Director_ConBuilderPremio_UsaPrimerPremioYRegistraPosicion()
        {
            var director = new DirectorCertificados();
            var premios = new List<(Premio premio, int posicion)>
            {
                (CrearPremio(21, "Final", "Innovacion"), 1)
            };

            Certificado certificado = director.Construir(
                new CertificadoPremioBuilder(),
                CrearUsuario(),
                CrearEvento(),
                premios,
                "EcoApp");

            Assert.Equal(TipoCertificado.Premio, certificado.Tipo);
            Assert.Equal("CERTIFICADO", certificado.Titulo);
            Assert.Equal("DE PREMIO", certificado.Subtitulo);
            Assert.Equal(21, certificado.PremioId);
            Assert.Equal(1, certificado.Posicion);
            Assert.Contains("EcoApp", certificado.TextoPrincipal);
            Assert.Contains("Final", certificado.TextoPrincipal);
            Assert.Contains("Innovacion", certificado.TextoPrincipal);
        }

        [Fact]
        public void CertificadoPremioBuilder_ConVariosPremios_IncluyeTodosLosReconocimientos()
        {
            var director = new DirectorCertificados();
            var premios = new List<(Premio premio, int posicion)>
            {
                (CrearPremio(31, "Popular", "UX"), 2),
                (CrearPremio(32, "Jurado", "Tecnica"), 3)
            };

            Certificado certificado = director.Construir(
                new CertificadoPremioBuilder(),
                CrearUsuario(),
                CrearEvento(),
                premios);

            Assert.Equal(31, certificado.PremioId);
            Assert.Equal(2, certificado.Posicion);
            Assert.Contains("Popular", certificado.TextoPrincipal);
            Assert.Contains("Jurado", certificado.TextoPrincipal);
            Assert.Contains("UX", certificado.TextoPrincipal);
            Assert.Contains("Tecnica", certificado.TextoPrincipal);
        }
    }
}
