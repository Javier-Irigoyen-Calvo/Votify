using Votify.Capas.Presentación.DTO;
using Votify.Capas.Presentación.Servicio;
namespace Votify.Capas.Lógica_de_negocio.TemplateMethod
{
    public abstract class GeneradorInformeMejora
    {
        protected readonly IServicio _servicio;
        protected GeneradorInformeMejora(IServicio servicio)
        {
            _servicio = servicio;
        }
        public async Task<HojaRutaDTO> EjecutarAlgoritmoAsync(int proyectoId, double notaMedia)
        {
            var data = await CargarDatosBase(proyectoId);
            data.NotaMedia = notaMedia; // Utilizar la nota calculada por el Dashboard
            return new HojaRutaDTO
            {
                Introduccion = PersonalizarSaludo(data), // Paso Fijo
                Hitos = await GenerarAnalisisEspecifico(data), // Paso Variable
                Conclusion = PersonalizarDespedida(data) // Paso Fijo
            };
        }
        private async Task<ProyectoDataDTO> CargarDatosBase(int proyectoId)
        {
            return await _servicio.ObtenerDatosParaHojaRutaAsync(proyectoId);
        }
        protected abstract Task<List<Hito>> GenerarAnalisisEspecifico(ProyectoDataDTO data);
        private string PersonalizarSaludo(ProyectoDataDTO data)
            => $"Hola {data.Autor}, analizando tu proyecto {data.Proyecto.Titulo}...";
        private string PersonalizarDespedida(ProyectoDataDTO data)
            => $"¡Mucho ánimo con tu nota media de {data.NotaMedia:F1}!";
    }
}