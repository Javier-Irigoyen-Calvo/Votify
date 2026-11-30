namespace Votify.Capas.Persistencia.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(); //Parece innecesario, pero de esta manera evitamos hacer SaveChangesAsync() cada vez que se use un repositorio, y lo hacemos solo al final de las operaciones, para mejorar el rendimiento.
        Task ResetDataBaseAsync(); //Este método es para limpiar la base de datos, útil para pruebas y desarrollo.
    }
}
