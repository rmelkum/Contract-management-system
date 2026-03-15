using ContractManagementSystem.Application.Models;


namespace ContractManagementSystem.Application.Interfaces.Services;

public interface ICompanyService
{
    
    Task<CompanyModel?> GetById(int id);
    Task<bool> ExistsById(int id);
    Task<List<CompanyModel>> GetAll();
    Task<bool> Update(CompanyModel model);
    Task<bool> Delete(int id);
    Task<bool> ExistsByName(string name);
}
