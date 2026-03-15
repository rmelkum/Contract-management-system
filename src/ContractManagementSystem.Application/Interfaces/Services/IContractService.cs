using ContractManagementSystem.Application.Models;


namespace ContractManagementSystem.Application.Interfaces.Services;

public interface IContractService : ICrudService<ContractModel> 
{
    Task<List<ContractModel>> GetByPosition(string position);
    Task<List<ContractModel>> GetByFirstName(string firstName);
    Task<List<ContractModel>> GetByLastName(string lastName);
    Task<List<ContractModel>> GetAllByEmployeeId(int employeeId);

}
