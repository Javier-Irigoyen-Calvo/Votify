using Votify.Capas.Presentación.DTO;

namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class ArchivoProyecto
    {
        public ArchivoProyecto()
        {
            this.nombreArchivo = string.Empty;
            this.nombreUnicoArchivo = string.Empty;
            this.urlArchivo = string.Empty;
            this.tamanoArchivo = 0;
            this.fechaSubida = DateTime.UtcNow;
            this.proyectoId = 0;
        }

        public ArchivoProyecto(string nombreArchivo, string nombreUnicoArchivo, string urlArchivo, long tamanoArchivo)
        {
            this.nombreArchivo = nombreArchivo;
            this.nombreUnicoArchivo = nombreUnicoArchivo;
            this.urlArchivo = urlArchivo;
            this.tamanoArchivo = tamanoArchivo;
            this.fechaSubida = DateTime.UtcNow;
        }

        public ArchivoProyectoDTO MapearAArchivoProyectoDTO()
        {
            return new ArchivoProyectoDTO
            {
                archivoProyectoId = this.archivoProyectoId,
                nombreArchivo = this.nombreArchivo,
                nombreUnicoArchivo = this.nombreUnicoArchivo,
                urlArchivo = this.urlArchivo,
                tamanoArchivo = this.tamanoArchivo,
                fechaSubida = this.fechaSubida,
                proyectoId = this.proyectoId
            };
        }
    }
}
