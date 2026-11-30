using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Threading.Tasks;
using Votify.Capas.Lógica_de_negocio.Domain;
using System.IO;
using System;
namespace Votify.Capas.Presentación.Servicio
{
    public class GeneradorCertificadoPdf : IGeneradorCertificadoPdf
    {
        public Task<byte[]> GenerarAsync(Certificado certificado)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(0);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(14).FontFamily(Fonts.Arial));

                    // 1. SOLUCIÓN AL FONDO: Cargamos la imagen
                    byte[] bgBytes = null;
                    if (File.Exists("wwwroot/images/certificado-bg.png"))
                    {
                        bgBytes = File.ReadAllBytes("wwwroot/images/certificado-bg.png");
                    }

                    // Usamos page.Background() en lugar de Layers. Se aplicará a toda la página (y páginas siguientes si las hay)
                    if (bgBytes != null)
                    {
                        page.Background().Image(bgBytes).FitUnproportionally(); // FitUnproportionally asegura que cubra el A4 completo sin dejar bordes blancos
                    }

                    string CalendarSvg = @"<svg width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='#0284c7' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'><rect x='3' y='4' width='18' height='18' rx='2' ry='2'></rect><line x1='16' y1='2' x2='16' y2='6'></line><line x1='8' y1='2' x2='8' y2='6'></line><line x1='3' y1='10' x2='21' y2='10'></line></svg>";
                    string ClockSvg = @"<svg width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='#0284c7' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'><circle cx='12' cy='12' r='10'></circle><polyline points='12 6 12 12 16 14'></polyline></svg>";
                    string ShieldSvg = @"<svg width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='#0284c7' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'><path d='M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z'></path><polyline points='9 12 11 14 15 10'></polyline></svg>";
                    string TrophySvg = @"<svg width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='#6366f1' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'><path d='M6 9H4.5a2.5 2.5 0 0 1 0-5H6'></path><path d='M18 9h1.5a2.5 2.5 0 0 0 0-5H18'></path><path d='M4 22h16'></path><path d='M10 14.66V17c0 .55-.47.98-.97 1.21C7.85 18.75 7 20.24 7 22'></path><path d='M14 14.66V17c0 .55.47.98.97 1.21C16.15 18.75 17 20.24 17 22'></path><path d='M18 2H6v7a6 6 0 0 0 12 0V2Z'></path></svg>";

                    // 2. SOLUCIÓN AL SALTO DE PÁGINA: Reducimos PaddingVertical de 60 a 40 y ajustamos PaddingTop interiores.
                    page.Content().PaddingVertical(40).PaddingHorizontal(100).Column(column =>
                    {
                        // Logo (Reducido ligeramente el alto para ahorrar espacio)
                        byte[] logoBytesActual = null;
                        var logoPath = "wwwroot/images/logo-votify.png";
                        if (!System.IO.File.Exists(logoPath)) logoPath = "wwwroot/logo-votify.png";
                        if (!System.IO.File.Exists(logoPath)) logoPath = "wwwroot/logo.png";

                        if (System.IO.File.Exists(logoPath))
                        {
                            logoBytesActual = System.IO.File.ReadAllBytes(logoPath);
                        }

                        if (logoBytesActual != null)
                        {
                            column.Item().AlignCenter().Height(60).Image(logoBytesActual).FitHeight();
                        }

                        // Title
                        var titleColor = "#0f172a";
                        column.Item().PaddingTop(15).Text(certificado.Titulo ?? "CERTIFICADO")
                            .FontSize(46).Bold().FontColor(titleColor).AlignCenter().LetterSpacing(0.05f).FontFamily(Fonts.TimesNewRoman);

                        // Subtitle
                        var subColor = certificado.Subtitulo?.ToUpper().Contains("PREMIO") == true ? "#4f46e5" : "#64748b";
                        column.Item().AlignCenter().Row(row => {
                            row.AutoItem().AlignMiddle().PaddingRight(10).Text("◆").FontColor("#cbd5e1").FontSize(14);
                            row.AutoItem().AlignMiddle().Text(certificado.Subtitulo ?? "DE PARTICIPACIÓN")
                                .FontSize(20).SemiBold().FontColor(subColor).LetterSpacing(0.15f);
                            row.AutoItem().AlignMiddle().PaddingLeft(10).Text("◆").FontColor("#cbd5e1").FontSize(14);
                        });

                        // Participant
                        column.Item().PaddingTop(20).Text("Otorgado a:")
                            .FontSize(14).FontColor(Colors.Grey.Medium).AlignCenter();

                        column.Item().PaddingTop(5).Text(certificado.NombreParticipante)
                            .FontSize(48).Italic().Bold().FontColor("#1e3a8a").AlignCenter().FontFamily(Fonts.Georgia);

                        // Main Text
                        column.Item().PaddingTop(20).Text(certificado.TextoPrincipal)
                            .FontSize(16).FontColor("#334155").LineHeight(1.5f).AlignCenter();

                        // Event Name with Trophy
                        column.Item().PaddingTop(15).AlignCenter().Row(row => {
                            row.AutoItem().AlignMiddle().PaddingRight(8).Width(24).Height(24).Svg(TrophySvg);
                            row.AutoItem().AlignMiddle().Text(certificado.NombreEvento)
                                .FontSize(22).Bold().FontColor("#4f46e5");
                        });

                        // Bottom Info Section
                        string rangoFechas = certificado.FechaEmision.ToString("dd MMM yyyy");
                        if (certificado.FechaInicio.HasValue && certificado.FechaFin.HasValue)
                        {
                            var inicio = certificado.FechaInicio.Value;
                            var fin = certificado.FechaFin.Value;
                            if (inicio.Year == fin.Year && inicio.Month == fin.Month && inicio.Day == fin.Day)
                                rangoFechas = $"{inicio.Day} {inicio.ToString("MMM")} {inicio.Year}";
                            else
                                rangoFechas = $"{inicio.ToString("dd MMM yyyy")} - {fin.ToString("dd MMM yyyy")}";
                        }

                        // Grid for Dates and Signatures
                        column.Item().PaddingTop(30).Grid(grid =>
                        {
                            grid.Columns(2);

                            // Left Side (Event Date & Verification)
                            grid.Item(1).Column(c =>
                            {
                                c.Item().Row(r => {
                                    r.AutoItem().PaddingRight(8).Width(20).Height(20).Svg(CalendarSvg);
                                    r.AutoItem().Column(col => {
                                        col.Item().Text("Fecha del evento:").FontSize(10).FontColor(Colors.Grey.Medium);
                                        col.Item().Text(rangoFechas).FontSize(12).SemiBold().FontColor("#1e293b");
                                    });
                                });
                                c.Item().PaddingTop(20).Row(r => {
                                    r.AutoItem().PaddingRight(8).Width(20).Height(20).Svg(ShieldSvg);
                                    r.AutoItem().Column(col => {
                                        col.Item().Text($"Cód. Verificación: {certificado.CodigoVerificacion}").FontSize(11).SemiBold().FontColor("#1e293b");
                                        col.Item().Text("Verifica la autenticidad de este certificado en").FontSize(9).FontColor(Colors.Grey.Medium);
                                        col.Item().Text("votify.com/verificar").FontSize(9).FontColor("#0284c7").SemiBold();
                                    });
                                });
                            });

                            // Right Side (Issue Date & Signature)
                            grid.Item(1).AlignRight().Column(c =>
                            {
                                c.Item().Row(r => {
                                    r.AutoItem().PaddingRight(8).Width(20).Height(20).Svg(ClockSvg);
                                    r.AutoItem().Column(col => {
                                        col.Item().Text("Emitido el:").FontSize(10).FontColor(Colors.Grey.Medium);
                                        col.Item().Text(certificado.FechaEmision.ToString("dd/MM/yyyy HH:mm")).FontSize(12).SemiBold().FontColor("#1e293b");
                                    });
                                });
                                c.Item().PaddingTop(20).Column(col => {
                                    col.Item().Text("Votify Platform").FontSize(22).Italic().FontColor("#1e293b").FontFamily(Fonts.Georgia);
                                    col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                                    col.Item().PaddingTop(3).Text("Generado por Votify Platform").FontSize(9).FontColor(Colors.Grey.Medium);
                                });
                            });
                        });
                    });
                });
            });

            return Task.FromResult(document.GeneratePdf());
        }
    }
}