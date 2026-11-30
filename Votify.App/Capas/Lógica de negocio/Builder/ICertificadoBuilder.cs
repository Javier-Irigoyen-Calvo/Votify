using System;
using Votify.Capas.Lógica_de_negocio.Domain;
namespace Votify.Capas.Lógica_de_negocio.Builder
{
    public interface ICertificadoBuilder
    {
        void ConstruirDatosBase(Usuario participante, Evento evento);
        void ConstruirTextos(string? nombreProyecto = null);
        void ConstruirDatosPremio(System.Collections.Generic.List<(Premio premio, int posicion)>? premios, string? nombreProyecto = null);
        Certificado ObtenerCertificado();
    }
}
