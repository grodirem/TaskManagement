namespace DAL.Interfaces;

public interface IRepository<T>
{
    Task Create(T entity);
    Task<bool> Delete(int id);
    Task<bool> Update(T entity);
    Task<T?> GetById(int id);
    Task<List<T>> GetAll();
}
