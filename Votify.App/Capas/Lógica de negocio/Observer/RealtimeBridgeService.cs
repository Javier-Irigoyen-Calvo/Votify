using Supabase;
using Supabase.Postgrest.Models;
using Supabase.Realtime.PostgresChanges;
using Supabase.Realtime.Interfaces;

namespace Votify.Capas.Lógica_de_negocio.Observer
{
    public class NotificacionRealtimeModel : BaseModel
    {
        public long usuarioid { get; set; }
    }

    public class RealtimeBridgeService : BackgroundService
    {
        private readonly ISujetoPresentacion _sujetoPresentacion;
        private readonly IConfiguration _configuration;
        private Client? _supabaseClient;
        private IRealtimeChannel? _channel;
        private IRealtimeChannel.PostgresChangesHandler? _handler;

        public RealtimeBridgeService(ISujetoPresentacion sujetoPresentacion, IConfiguration configuration)
        {
            _sujetoPresentacion = sujetoPresentacion;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                var supabaseUrl = _configuration["SupabaseUrl"];
                var supabaseKey = _configuration["SupabaseKey"];

                _supabaseClient = new Client(supabaseUrl, supabaseKey, new SupabaseOptions
                {
                    AutoRefreshToken = true,
                    AutoConnectRealtime = true
                });

                await _supabaseClient.InitializeAsync();

                await _supabaseClient.Realtime.ConnectAsync();

                _channel = _supabaseClient.Realtime.Channel("realtime-notificaciones");

                var options = new PostgresChangesOptions(
                    schema: "public",
                    table: "notificacion",
                    eventType: PostgresChangesOptions.ListenType.All,
                    filter: null,
                    parameters: null
                );

                _channel.Register(options);

                _handler = (sender, response) =>
                {
                    try
                    {
                        var model = response.Model<NotificacionRealtimeModel>();
                        if (model is not null)
                        {
                            _sujetoPresentacion.NotificarAsync("NotificacionNueva", (int)model.usuarioid).ConfigureAwait(false).GetAwaiter().GetResult();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[RealtimeBridge] Error: {ex.Message}");
                    }
                };

                _channel.AddPostgresChangeHandler(PostgresChangesOptions.ListenType.Inserts, _handler);
                _channel.AddPostgresChangeHandler(PostgresChangesOptions.ListenType.Updates, _handler);

                _channel.Subscribe();

                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RealtimeBridge] Error de inicialización: {ex.Message}");
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            if (_channel is not null && _handler is not null)
            {
                _channel.RemovePostgresChangeHandler(PostgresChangesOptions.ListenType.Inserts, _handler);
                _channel.RemovePostgresChangeHandler(PostgresChangesOptions.ListenType.Updates, _handler);
                _channel.Unsubscribe();
            }

            if (_supabaseClient?.Realtime is not null)
            {
                _supabaseClient.Realtime.Disconnect();
            }

            await base.StopAsync(cancellationToken);
        }
    }
}
