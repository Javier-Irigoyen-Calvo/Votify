using System.Reflection;
using Votify.Capas.Lógica_de_negocio.Adapter;
using Votify.Capas.Lógica_de_negocio.TemplateMethod;
using Votify.Capas.Presentación.DTO;
using Votify.Capas.Presentación.Servicio;
using Xunit;

namespace Pruebas
{
    public class PruebasTemplateMethod
    {
        [Fact]
        public async Task EjecutarAlgoritmoAsync_ConRespuestaIAValida_CombinaPasosFijosYVariables()
        {
            var datos = CrearDatosProyecto();
            IServicio servicio = ServicioFakeProxy.Crear(datos, out var servicioFake);
            var ia = new GeneradorIAFake("""
                [
                  {
                    "Titulo": "Mejorar demo",
                    "Objetivo": "Hacer mas clara la propuesta",
                    "AccionesRecomendadas": ["Reducir pasos", "Mostrar metricas", "Preparar cierre"],
                    "ImpactoEstimado": "9"
                  }
                ]
                """);
            var generador = new GeneradorInformeMejoraIA(servicio, ia);

            HojaRutaDTO hojaRuta = await generador.EjecutarAlgoritmoAsync(25, 8.4);

            Assert.Equal(25, servicioFake.ProyectoSolicitado);
            Assert.StartsWith("Hola Ana", hojaRuta.Introduccion);
            Assert.Contains("EcoApp", hojaRuta.Introduccion);
            Assert.Contains("8", hojaRuta.Conclusion);
            Assert.Single(hojaRuta.Hitos);
            Assert.Equal("Mejorar demo", hojaRuta.Hitos[0].Titulo);
            Assert.Equal("9", hojaRuta.Hitos[0].ImpactoEstimado);
            Assert.Contains("Gran demo", ia.UltimoPrompt);
            Assert.Contains("Usabilidad", ia.UltimoPrompt);
            Assert.Contains("Navegacion confusa", ia.UltimoPrompt);
        }

        [Fact]
        public async Task EjecutarAlgoritmoAsync_ConJsonEnvueltoEnMarkdown_LimpiaRespuestaYDeserializa()
        {
            IServicio servicio = ServicioFakeProxy.Crear(CrearDatosProyecto(), out _);
            var ia = new GeneradorIAFake("""
                ```json
                [{"Titulo":"Refuerzo tecnico","Objetivo":"Mejorar arquitectura","AccionesRecomendadas":["Separar capas"],"ImpactoEstimado":"10"}]
                ```
                """);
            var generador = new GeneradorInformeMejoraIA(servicio, ia);

            HojaRutaDTO hojaRuta = await generador.EjecutarAlgoritmoAsync(1, 7.0);

            Assert.Single(hojaRuta.Hitos);
            Assert.Equal("Refuerzo tecnico", hojaRuta.Hitos[0].Titulo);
        }

        [Fact]
        public async Task EjecutarAlgoritmoAsync_CuandoIAFalla_DevuelveHitoDeErrorControlado()
        {
            IServicio servicio = ServicioFakeProxy.Crear(CrearDatosProyecto(), out _);
            var ia = new GeneradorIAFake("respuesta-no-json");
            var generador = new GeneradorInformeMejoraIA(servicio, ia);

            HojaRutaDTO hojaRuta = await generador.EjecutarAlgoritmoAsync(1, 4.2);

            Assert.Single(hojaRuta.Hitos);
            Assert.Equal("Error en IA", hojaRuta.Hitos[0].Titulo);
            Assert.Contains("Intentar de nuevo", hojaRuta.Hitos[0].AccionesRecomendadas);
        }

        private static ProyectoDataDTO CrearDatosProyecto()
        {
            return new ProyectoDataDTO
            {
                Autor = "Ana",
                Proyecto = new ProyectoDTO
                {
                    proyectoId = 25,
                    Titulo = "EcoApp",
                    Descripcion = "Aplicacion para reciclar mejor"
                },
                Votos = new List<VotoDTO>
                {
                    new VotoDTO
                    {
                        puntuacionFinal = 8.5,
                        comentario = "Gran demo",
                        DimensionesValor = new List<DimensionValorDTO>
                        {
                            new DimensionValorDTO
                            {
                                nombre = "Usabilidad",
                                comentarioDimensionValor = "Navegacion confusa"
                            }
                        }
                    }
                }
            };
        }

        private sealed class GeneradorIAFake : IGeneradorIA
        {
            private readonly string _respuesta;

            public GeneradorIAFake(string respuesta)
            {
                _respuesta = respuesta;
            }

            public string UltimoPrompt { get; private set; } = string.Empty;

            public Task<string> AnalizarFeedbackAsync(string prompt)
            {
                UltimoPrompt = prompt;
                return Task.FromResult(_respuesta);
            }
        }

        private class ServicioFakeProxy : DispatchProxy
        {
            public ProyectoDataDTO Datos { get; set; } = new();
            public int? ProyectoSolicitado { get; private set; }

            public static IServicio Crear(ProyectoDataDTO datos, out ServicioFakeProxy proxy)
            {
                var servicio = Create<IServicio, ServicioFakeProxy>();
                proxy = (ServicioFakeProxy)(object)servicio;
                proxy.Datos = datos;
                return servicio;
            }

            protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
            {
                if (targetMethod?.Name == nameof(IServicio.ObtenerDatosParaHojaRutaAsync))
                {
                    ProyectoSolicitado = (int)args![0]!;
                    return Task.FromResult(Datos);
                }

                throw new NotImplementedException(targetMethod?.Name);
            }
        }
    }
}