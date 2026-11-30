namespace Votify.Capas.Persistencia.Interfaces
{
    public interface IRepositorio<T> where T : class
    {
        Task<List<T>> GetAllAsync();

        IQueryable<T> AsQueryable();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}
