using ContractManagementSystem.Application.Models;
using ContractManagementSystem.Application.Interfaces.Services;
using ContractManagementSystem.Application.Interfaces.Repositories;
using ContractManagementSystem.Application.Interfaces.Mappers;
using ContractManagementSystem.Application.Interfaces.Security;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Domain.Enums;



namespace ContractManagementSystem.Infrastructure.Services;

public class ContractService : IContractService
{
    private readonly IContractRepository _repository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IContractMapper _mapper;
    private readonly IUserContext _userContext;

    public ContractService(IContractRepository repository, IContractMapper mapper, IUserContext currentUser, IEmployeeRepository employeeRepository)
    {
        this._repository = repository;
        this._mapper = mapper;
        this._userContext = currentUser;
        this._employeeRepository = employeeRepository;
    }

    public async Task<bool> ExistsById(int id)
    {
        return await this._repository.ExistsById(id);
    }

    public async Task<ContractModel> Add(ContractModel contract)
    {
        var employee = await this._employeeRepository.GetById(contract.EmployeeId);
        if (employee == null)
        {
            throw new KeyNotFoundException();
        }
        if (!this._userContext.IsSuperAdmin && employee.CompanyId != this._userContext.CompanyId)
        {
            throw new UnauthorizedAccessException("Company ID mismatch");
        }

        var entity = _mapper.ModelToEntity(contract);
        var newEntity = await this._repository.Add(entity);
        return this._mapper.EntityToModel(newEntity);
    }

    public async Task<ContractModel?> GetById(int id)
    {
        var contract = await this._repository.GetById(id);
        if (contract == null)
        {
            throw new KeyNotFoundException();

        }

        var employee = await this._employeeRepository.GetById(contract.EmployeeId);
        if (employee == null)
        {
            throw new KeyNotFoundException();
        }
        if (this._userContext.Role < UserRole.Admin && this._userContext.EmployeeId != employee.Id)
        {
            throw new UnauthorizedAccessException("You can only access your own contract.");
        }

        if (!this._userContext.IsSuperAdmin && this._userContext.CompanyId != employee.CompanyId)
        {
            throw new UnauthorizedAccessException("Company ID mismatch");
        }

        return _mapper.EntityToModel(contract);
    }

    public async Task<List<ContractModel>> GetAll()
    {
        List<ContractEntity> contractEntities;

        if (this._userContext.IsSuperAdmin)
        {
            contractEntities = await this._repository.GetAll();
        }
        else if (this._userContext.IsAdmin)
        {
            contractEntities = await this._repository.GetAllByCompanyId(this._userContext.CompanyId);
        }
        else
        {
            contractEntities = await this._repository.GetAllByEmployeeId(this._userContext.EmployeeId);
        }

        return this._mapper.EntityListToModel(contractEntities);;
    }

    public async Task<bool> Update(ContractModel model)
    {
        if (!await this.ExistsById(model.Id))
        {
            throw new Exception($"Contract with Id: {model.Id} does NOT exist!");
        }

        var employee = await this._employeeRepository.GetById(model.EmployeeId);
        if (employee == null)
        {
            throw new KeyNotFoundException();
        }

        if (!this._userContext.IsSuperAdmin && employee.CompanyId != this._userContext.CompanyId)
        {
            throw new UnauthorizedAccessException("Company Id mismatch");
        }

        return await this._repository.Update(_mapper.ModelToEntity(model));
    }

    public async Task<bool> Delete(int id)
    {
        if (!await this.ExistsById(id))
        {
            throw new Exception($"Contract with Id: {id} does NOT exist!");
        }

        var contract = await this._repository.GetById(id);
        if (contract == null)
        {
            throw new KeyNotFoundException();
        }
        var employee = await this._employeeRepository.GetById(contract.EmployeeId);
        if (employee == null)
        {
            throw new KeyNotFoundException();
        }

        if (!this._userContext.IsSuperAdmin && employee.CompanyId != this._userContext.CompanyId)
        {
            throw new UnauthorizedAccessException("Company Id mismatch");
        }

        return await this._repository.Delete(id);
    }

    public async Task<List<ContractModel>> GetByPosition(string position)
    {
        List<ContractEntity> contractEntities;

        if (this._userContext.IsSuperAdmin)
        {
            contractEntities = await this._repository.GetByPosition(position);
        }
        else
        {
            List<ContractEntity> allContracts = await this._repository.GetByPosition(position);
            contractEntities = new List<ContractEntity>();

            foreach (var contract in allContracts)
            {
                var employee = await this._employeeRepository.GetById(contract.EmployeeId);
                if (employee != null && employee.CompanyId == this._userContext.CompanyId)
                {
                    contractEntities.Add(contract);
                }
            }
        }
        List<ContractModel> contractModels = new List<ContractModel>();

        foreach (var entity in contractEntities)
        {
            contractModels.Add(_mapper.EntityToModel(entity));
        }
        return contractModels;
    }

    public async Task<List<ContractModel>> GetByFirstName(string firstName)
    {
        List<ContractEntity> contractEntities;

        if (this._userContext.IsSuperAdmin)
        {
            contractEntities = await this._repository.GetByFirstName(firstName);
        }
        else
        {
            List<ContractEntity> allContracts = await this._repository.GetByFirstName(firstName);
            contractEntities = new List<ContractEntity>();

            foreach (var contract in allContracts)
            {
                var employee = await this._employeeRepository.GetById(contract.EmployeeId);
                if (employee != null && employee.CompanyId == this._userContext.CompanyId)
                {
                    contractEntities.Add(contract);
                }
            }
        }
        List<ContractModel> contractModels = new List<ContractModel>();

        foreach (var entity in contractEntities)
        {
            contractModels.Add(_mapper.EntityToModel(entity));
        }
        return contractModels;
    }

    public async Task<List<ContractModel>> GetByLastName(string lastName)
    {
        List<ContractEntity> contractEntities;
        if (this._userContext.IsSuperAdmin)
        {
            contractEntities = await this._repository.GetByLastName(lastName);
        }
        else
        {
            List<ContractEntity> allContracts = await this._repository.GetByLastName(lastName);
            contractEntities = new List<ContractEntity>();

            foreach (var contract in allContracts)
            {
                var employee = await this._employeeRepository.GetById(contract.EmployeeId);
                if (employee != null && employee.CompanyId == this._userContext.CompanyId)
                {
                    contractEntities.Add(contract);
                }
            }
        }
        List<ContractModel> contractModels = new List<ContractModel>();

        foreach (var entity in contractEntities)
        {
            contractModels.Add(_mapper.EntityToModel(entity));
        }
        return contractModels;
    }

    public async Task<List<ContractModel>> GetAllByEmployeeId(int employeeId)
    {
        List<ContractEntity> contractEntities = await _repository.GetAllByEmployeeId(employeeId);
        List<ContractModel> contractModels = new List<ContractModel>();
        foreach (var entity in contractEntities)
            contractModels.Add(_mapper.EntityToModel(entity));

        return contractModels;
    }
}
