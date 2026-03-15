using ContractManagementSystem.Application.Models;


namespace ContractManagementSystem.Application.Interfaces.Services;

public interface IEmployeeService 
{
    Task<EmployeeModel> Add(int companyId, EmployeeModel employee, LoginModel login);
    Task<EmployeeModel?> GetById(int id);
    Task<bool> ExistsById(int id);
    Task<List<EmployeeModel>> GetAll();
    Task<bool> Update(EmployeeModel model);
    Task<bool> Delete(int id);
}
