using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Lógica_de_negocio.Builder
{
    public class DirectorCertificados
    {
        public Certificado Construir(ICertificadoBuilder builder, 
                                    Usuario participante, 
                                    Evento evento, 
                                    System.Collections.Generic.List<(Premio premio, int posicion)>? premios = null, 
                                    string? nombreProyecto = null)
        {
            builder.ConstruirDatosBase(participante, evento);
            builder.ConstruirTextos(nombreProyecto);
            builder.ConstruirDatosPremio(premios, nombreProyecto);
            return builder.ObtenerCertificado();
        }
    }
}
