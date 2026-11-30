using System.Threading.Tasks;
using Votify.Capas.Lógica_de_negocio.Domain;

namespace Votify.Capas.Presentación.Servicio
{
    public interface IGeneradorCertificadoPdf
    {
        Task<byte[]> GenerarAsync(Certificado certificado);
    }
}