using ContractManagementSystem.Domain.Entities;

namespace ContractManagementSystem.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<bool> ExistsByUsername(string username);
    Task Add(CompanyEntity company, EmployeeEntity employee, UserEntity user);
    Task<EmployeeEntity> AddByCompanyId(int companyId, EmployeeEntity employee, UserEntity user);
    Task<UserEntity?> GetByUsername(string username);
}
