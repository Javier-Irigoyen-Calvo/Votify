using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Presentación.Servicio;

namespace Votify.Capas.Persistencia.DB
{
    public class VotifyDbContext : DbContext
    {
        public VotifyDbContext(DbContextOptions<VotifyDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> SetUsuarios { get; set; }
        public DbSet<Evento> SetEventos { get; set; }
        public DbSet<Proyecto> SetProyectos { get; set; }
        public DbSet<Voto> SetVotos { get; set; }
        public DbSet<Categoria> SetCategorias { get; set; }
        public DbSet<Premio> SetPremios { get; set; }
        public DbSet<Inscripcion> SetInscripciones { get; set; }
        public DbSet<Votacion> SetVotaciones { get; set; }
        public DbSet<DimensionValor> SetDimensionesValor { get; set; }
        public DbSet<ArchivoProyecto> SetArchivosProyecto { get; set; }
        public DbSet<Notificacion> SetNotificaciones { get; set; }
        public DbSet<Certificado> SetCertificados { get; set; }
        public DbSet<RankingManual> SetRankingsManuales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.email)
                .IsUnique();

            // Configuración para el TPT (Table Per Type)

            // EVENTOS
            modelBuilder.Entity<Evento>().ToTable("SetEventos");
            modelBuilder.Entity<EventoPred>().ToTable("SetEventosPredeterminados");
            // ejemplo si se añaden otros tipos:
            // modelBuilder.Entity<EventoHackathon>().ToTable("SetEventosHackathons");

            // VOTOS
            modelBuilder.Entity<Voto>().ToTable("SetVotos");
        }
    }
}
    

