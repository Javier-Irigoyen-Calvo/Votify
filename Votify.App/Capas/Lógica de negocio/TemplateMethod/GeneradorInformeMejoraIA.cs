using System.Text.Json;
using Votify.Capas.Lógica_de_negocio.Adapter;
using Votify.Capas.Presentación.DTO;
using Votify.Capas.Presentación.Servicio;
namespace Votify.Capas.Lógica_de_negocio.TemplateMethod
{
    public class GeneradorInformeMejoraIA : GeneradorInformeMejora
    {
        private readonly IGeneradorIA _generadorIA;
        public GeneradorInformeMejoraIA(IServicio servicio, IGeneradorIA generadorIA) : base(servicio)
        {
            _generadorIA = generadorIA;
        }
        protected override async Task<List<Hito>> GenerarAnalisisEspecifico(ProyectoDataDTO data)
        {
            var votosConComentario = data.Votos
                .Where(v => !string.IsNullOrWhiteSpace(v.comentario) || (v.DimensionesValor != null && v.DimensionesValor.Any(d => !string.IsNullOrWhiteSpace(d.comentarioDimensionValor))))
                .ToList();

            string feedbackContext = "";
            if (votosConComentario.Any())
            {
                feedbackContext = "\nFeedback recibido de jurado/público:\n";
                foreach (var v in votosConComentario)
                {
                    feedbackContext += $"- Voto ({v.puntuacionFinal:F1} ptos): {v.comentario}\n";
                    if (v.DimensionesValor != null)
                    {
                        foreach (var dim in v.DimensionesValor.Where(d => !string.IsNullOrWhiteSpace(d.comentarioDimensionValor)))
                        {
                            feedbackContext += $"  * {dim.nombre}: {dim.comentarioDimensionValor}\n";
                        }
                    }
                }
            }
            // Prompt construction
            string prompt = $@"
            Actúa como un experto consultor de proyectos. 
            Analiza el siguiente proyecto y su feedback para generar una lista de 3 a 5 hitos de mejora muy concretos.            
            Proyecto: {data.Proyecto.Titulo}
            Descripción: {data.Proyecto.Descripcion}
            Indicador actual en la votación seleccionada: {data.NotaMedia:F1}
            {feedbackContext}

            Devuelve la respuesta ESTRICTAMENTE en formato JSON como un array de objetos, donde cada objeto tenga:
            - Titulo (string, ej. 'Refuerzo Técnico')
            - Objetivo (string, una línea explicando el objetivo principal)
            - AccionesRecomendadas (array de strings, 3 acciones concretas de mejora)
            - ImpactoEstimado (string, un valor numérico ligeramente superior al indicador actual en esta votación ({data.NotaMedia:F1}) para mostrar el potencial de mejora tras aplicar el hito. Si el indicador son votos, expresa la cantidad de votos que podría alcanzar, sin decimales, que sean solo números enteros, sin palabras extras)
            
            No incluyas markdown, solo el JSON raw.
            ";
            try
            {
                var jsonRespuesta = await _generadorIA.AnalizarFeedbackAsync(prompt);

                // Limpiar posibles backticks del json devuelto por Gemini
                if (jsonRespuesta.StartsWith("```json"))
                {
                    jsonRespuesta = jsonRespuesta.Substring(7, jsonRespuesta.Length - 10);
                }
                else if (jsonRespuesta.StartsWith("```"))
                {
                    jsonRespuesta = jsonRespuesta.Substring(3, jsonRespuesta.Length - 6);
                }
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var hitos = JsonSerializer.Deserialize<List<Hito>>(jsonRespuesta.Trim(), opciones);

                return hitos ?? new List<Hito>();
            }
            catch (Exception)
            {
                // En caso de error, devolvemos una lista vacía o un hito por defecto
                return new List<Hito>
                {
                    new Hito
                    {
                        Titulo = "Error en IA",
                        Objetivo = "Fallo en la comunicación con la IA.",
                        AccionesRecomendadas = new List<string> { "Revisar conexión", "Intentar de nuevo" },
                        ImpactoEstimado = "-"
                    }
                };
            }
        }
    }
}