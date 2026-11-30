using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using Votify.Capas.Lógica_de_negocio.Adapter;
using Xunit;

namespace Pruebas
{
    public class PruebasAdapterGeminiAI
    {
        [Fact]
        public async Task GeminiAIAdapter_AnalizarFeedbackAsync_ConviertePromptARequestYExtraeTexto()
        {
            var handler = new HttpMessageHandlerFake(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                    {
                      "candidates": [
                        {
                          "content": {
                            "parts": [
                              { "text": "Respuesta adaptada" }
                            ]
                          }
                        }
                      ]
                    }
                    """, Encoding.UTF8, "application/json")
            });
            var httpClient = new HttpClient(handler);
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Gemini:ApiKey"] = "clave-test"
                })
                .Build();
            var adapter = new GeminiAIAdapter(configuration, httpClient);

            string resultado = await adapter.AnalizarFeedbackAsync("Analiza este proyecto");

            Assert.Equal("Respuesta adaptada", resultado);
            Assert.Equal(HttpMethod.Post, handler.UltimaRequest!.Method);
            Assert.Contains("gemini-2.5-flash:generateContent", handler.UltimaRequest.RequestUri!.ToString());
            Assert.Contains("key=clave-test", handler.UltimaRequest.RequestUri.ToString());
            Assert.Contains("Analiza este proyecto", handler.UltimoBody);
        }

        [Fact]
        public async Task GeminiAIAdapter_AnalizarFeedbackAsync_RespuestaNoExitosa_DevuelveCadenaVacia()
        {
            var handler = new HttpMessageHandlerFake(new HttpResponseMessage(HttpStatusCode.Unauthorized));
            var httpClient = new HttpClient(handler);
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Gemini:ApiKey"] = "clave-test"
                })
                .Build();
            var adapter = new GeminiAIAdapter(configuration, httpClient);

            string resultado = await adapter.AnalizarFeedbackAsync("Prompt");

            Assert.Equal(string.Empty, resultado);
        }

        private sealed class HttpMessageHandlerFake : HttpMessageHandler
        {
            private readonly HttpResponseMessage _response;

            public HttpMessageHandlerFake(HttpResponseMessage response)
            {
                _response = response;
            }

            public HttpRequestMessage? UltimaRequest { get; private set; }
            public string UltimoBody { get; private set; } = string.Empty;

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                UltimaRequest = request;
                UltimoBody = request.Content == null
                    ? string.Empty
                    : await request.Content.ReadAsStringAsync(cancellationToken);

                return _response;
            }
        }
    }
}