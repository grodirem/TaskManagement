namespace DAL.Interfaces;

public interface IRepository<T>
{
    Task Create(T entity);
    Task Delete(int id);
    Task Update(T entity);
    Task<T> GetById(int id);
    Task<List<T>> GetAll();
}
