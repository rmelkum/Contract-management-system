using ContractManagementSystem.Domain.Entities;

namespace ContractManagementSystem.Application.Interfaces.Repositories;

public interface ICompanyRepository : ICrudRepository<CompanyEntity>
{
    Task<bool> ExistsByName(string name);  
}
