using Microsoft.EntityFrameworkCore;
using Votify.Capas.Persistencia.Interfaces;

namespace Votify.Capas.Persistencia.DB
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly VotifyDbContext _context;
        public UnitOfWork(VotifyDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task ResetDataBaseAsync()
        {
            await _context.Database.ExecuteSqlRawAsync("DROP SCHEMA public CASCADE; CREATE SCHEMA public;");
            await _context.Database.MigrateAsync();
        }

    }
}
