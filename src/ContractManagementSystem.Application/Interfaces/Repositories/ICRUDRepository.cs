namespace ContractManagementSystem.Application.Interfaces.Repositories;

public interface ICrudRepository<T> where T : class
{
    Task<T> Add(T entity);
    Task<List<T>> GetAll();
    Task<T?> GetById(int id);
    Task<bool> ExistsById(int id);
    Task<bool> Update(T entity);
    Task<bool> Delete(int id);
}
