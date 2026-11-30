using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Radzen;
using System.Net.NetworkInformation;
using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Lógica_de_negocio.Observer;
using Votify.Capas.Lógica_de_negocio.Proxy;
using Votify.Capas.Persistencia;
using Votify.Capas.Persistencia.DB;
using Votify.Capas.Persistencia.Interfaces;
using Votify.Capas.Persistencia.Repositorios;
using Votify.Capas.Presentación.Servicio;
using Votify.Capas.Lógica_de_negocio.Adapter;
using Votify.Capas.Lógica_de_negocio.TemplateMethod;


var builder = WebApplication.CreateBuilder(args);

// 1. Conexión a Base de Datos (PostgreSQL)
builder.Services.AddDbContext<VotifyDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Registro de Servicios (Inyección de Dependencias)
builder.Services.AddScoped(typeof(IRepositorio<>), typeof(Repositorio<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IServicio, Servicio>();
builder.Services.AddScoped<IGestionArchivos, GestionArchivosReal>();

// 2.5 Configuración de IA (Gemini vía OpenAI endpoint)
// 2.5 Configuración de IA (Gemini vía GeminiAIAdapter)
builder.Services.AddScoped<IGeneradorIA, GeminiAIAdapter>();
builder.Services.AddScoped<GeneradorInformeMejora, GeneradorInformeMejoraIA>();

// 3. Patrón Observer - Notificaciones de votaciones
builder.Services.AddSingleton<ISujetoVotacion>(sp =>
{
    var sujeto = new SujetoVotacion();
    var observador = new ObservadorNotificacionVotacion(sp);
    sujeto.Suscribir(observador);
    return sujeto;
});
builder.Services.AddHostedService<VotacionMonitorService>();

// 3. Soporte para Blazor Server y Controladores API
builder.Services.AddRazorPages(options =>
{
    // Esto le dice a .NET que busque las páginas en la raíz o en otra carpeta
    options.RootDirectory = "/Capas/Presentación";
});
builder.Services.AddServerSideBlazor();
builder.Services.AddControllers(); // Solo para las APIs
builder.Services.AddRadzenComponents();

builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();

// --- Configuración de Supabase ---
var supabaseUrl = builder.Configuration["SupabaseUrl"];
var supabaseKey = builder.Configuration["SupabaseKey"];

// Registrar el cliente de Supabase
builder.Services.AddScoped<Supabase.Client>(_ =>
    new Supabase.Client(supabaseUrl, supabaseKey, new Supabase.SupabaseOptions
    {
        AutoRefreshToken = true,
        AutoConnectRealtime = true
    }));

builder.Services.AddSingleton<ISujetoPresentacion, SujetoPresentacion>();
builder.Services.AddSingleton<Votify.Capas.Lógica_de_negocio.Observer.ISujetoEvento, Votify.Capas.Lógica_de_negocio.Observer.SujetoEvento>();

builder.Services.AddSingleton<Votify.Capas.Presentación.Servicio.IGeneradorCertificadoPdf, Votify.Capas.Presentación.Servicio.GeneradorCertificadoPdf>();

builder.Services.AddSingleton<Votify.Capas.Lógica_de_negocio.Observer.IObservadorEvento, Votify.Capas.Presentación.Observer.ObservadorCertificados>();

// Servicio puente que conecta cambios en tiempo real de Supabase con el patrón Observer
builder.Services.AddHostedService<Votify.Capas.Lógica_de_negocio.Observer.RealtimeBridgeService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    var sujetoEvento = scope.ServiceProvider.GetRequiredService<Votify.Capas.Lógica_de_negocio.Observer.ISujetoEvento>();
    var observadorCertificados = scope.ServiceProvider.GetRequiredService<Votify.Capas.Lógica_de_negocio.Observer.IObservadorEvento>();
    sujetoEvento.Suscribir(observadorCertificados);
}

// Asignar el ServiceProvider al Servicio para el timer de notificaciones
Votify.Capas.Presentación.Servicio.Servicio.ServiceProvider = app.Services;

// --- Configuración del Pipeline ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 4. Mapeo de rutas
app.MapControllers();      // Para tus controladores
app.MapBlazorHub();        // Para Blazor Server
app.MapFallbackToPage("/_Host"); // Página principal de Blazor

app.Run();