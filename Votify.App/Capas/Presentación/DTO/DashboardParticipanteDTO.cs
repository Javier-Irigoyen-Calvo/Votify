using System.Collections.Generic;

namespace Votify.Capas.Presentación.DTO
{
    public class DashboardParticipanteDTO
    {
        public int ProyectoId { get; set; }
        public int CategoriaId { get; set; }
        public int VotacionId { get; set; }
        public string TituloProyecto { get; set; }
        public string NombreEvento { get; set; }
        public string NombreCategoria { get; set; }
        public string NombreVotacion { get; set; }
        public string Autor { get; set; }
        public int ModoVotacion { get; set; } // 0 = Simple, 1 = Puntos, 2 = Baremado
        public int PuntosMaximos { get; set; } // Solo para modo de votación de puntos

        // Estadísticas Generales
        public double PuntuacionMedia { get; set; }
        public double MediaGlobalCategoria { get; set; }
        public double MejorPuntuacionCategoria { get; set; }
        public int PosicionRanking { get; set; }
        public int TotalProyectosEnCategoria { get; set; }
        public int TotalVotosRecibidos { get; set; }

        // Desglose por dimensiones
        public List<DimensionEstadisticaDTO> Dimensiones { get; set; } = new List<DimensionEstadisticaDTO>();

        // Nuevas Métricas
        public List<DistribucionNotaDTO> DistribucionNotas { get; set; } = new List<DistribucionNotaDTO>();
        public double TasaParticipacion { get; set; }
        public string EtiquetaConsenso { get; set; }
        public string FortalezaDestacada { get; set; }
        public string AreaMejora { get; set; }

        // Comentarios cualitativos
        public List<VotoDTO> VotosDetallados { get; set; } = new List<VotoDTO>();
    }

    public class DistribucionNotaDTO
    {
        public string Nota { get; set; }
        public int Cantidad { get; set; }
        public double CantidadVisible => Cantidad > 0 ? Cantidad : double.NaN;
    }

    public class DimensionEstadisticaDTO
    {
        public string Nombre { get; set; }
        public double MiMedia { get; set; }
        public double MediaGlobal { get; set; }
        public double MiMediaEscalada => MiMedia * 10;
        public double MediaGlobalEscalada => MediaGlobal * 10;
        public double Peso { get; set; }
    }

    public class DashboardContextoDTO
    {
        public int ProyectoId { get; set; }
        public int CategoriaId { get; set; }
        public int VotacionId { get; set; }
        public string NombreCategoria { get; set; }
        public string NombreVotacion { get; set; }
        public int ModoVotacion { get; set; }
        public int PuntosMaximos { get; set; }
        public string DashboardKey => $"{ProyectoId}:{CategoriaId}:{VotacionId}";
        public string NombreContexto => $"{NombreCategoria} - {NombreVotacion}";
    }
}
