using ContractManagementSystem.Domain.Entities;

namespace ContractManagementSystem.Application.Interfaces.Repositories;

public interface IContractRepository : ICrudRepository<ContractEntity> 
{
    Task<List<ContractEntity>> GetByPosition(string position);
    Task<List<ContractEntity>> GetByFirstName(string firstName);
    Task<List<ContractEntity>> GetByLastName(string lastName);
    Task<List<ContractEntity>> GetAllByEmployeeId(int employeeId);
    Task<List<ContractEntity>> GetAllByCompanyId(int companyId);
    
}
