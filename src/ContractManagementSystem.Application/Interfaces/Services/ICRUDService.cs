namespace ContractManagementSystem.Application.Interfaces.Services;

public interface ICrudService<T> where T : class
{
    Task<T> Add(T model);
    Task<T?> GetById(int id);
    Task<bool> ExistsById(int id);
    Task<List<T>> GetAll();
    Task<bool> Update(T model);
    Task<bool> Delete(int id);
}
