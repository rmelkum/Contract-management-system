using ContractManagementSystem.Domain.Entities;

namespace ContractManagementSystem.Application.Interfaces.Repositories;

public interface IEmployeeRepository : ICrudRepository<EmployeeEntity>
{
    Task<List<EmployeeEntity>> GetAllByCompanyID(int companyID);
}
