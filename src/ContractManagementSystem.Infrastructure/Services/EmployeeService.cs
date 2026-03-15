using ContractManagementSystem.Application.Models;
using ContractManagementSystem.Application.Interfaces.Services;
using ContractManagementSystem.Application.Interfaces.Repositories;
using ContractManagementSystem.Application.Interfaces.Mappers;
using ContractManagementSystem.Application.Interfaces.Security;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Domain.Enums;

namespace ContractManagementSystem.Infrastructure.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly IEmployeeMapper _mapper;
    private readonly IUserMapper _userMapper;
    private readonly IUserContext _userContext;


    public EmployeeService(IEmployeeRepository repository,IUserRepository userRepository, IEmployeeMapper mapper, IUserContext userContext,IUserMapper userMapper)
    {
        this._repository = repository;
        this._userRepository = userRepository;
        this._mapper = mapper;
        this._userContext = userContext;
        this._userMapper = userMapper;
    }

    public async Task<bool> ExistsById(int id)
    {
        return await this._repository.ExistsById(id);
    }

    public async Task<EmployeeModel> Add(int companyId,EmployeeModel employee,LoginModel login)
    {
        var employeeEntity = _mapper.ModelToEntity(employee);
        var userEntity = this._userMapper.ModelToEntity(login);

        var newEmployeeEntity = await this._userRepository.AddByCompanyId(companyId, employeeEntity, userEntity); 
        
        return this._mapper.EntityToModel(newEmployeeEntity);
    }

    public async Task<EmployeeModel?> GetById(int id)
    {
        if (this._userContext.Role < UserRole.Admin && this._userContext.EmployeeId != id)
        {
            throw new UnauthorizedAccessException("Employe ID mismatch");
        }

        var employeeEntity = await _repository.GetById(id);
        if (employeeEntity == null)
        {
            return null;
        }

        if (this._userContext.IsSuperAdmin)
        {
            return _mapper.EntityToModel(employeeEntity);
        }

        if (this._userContext.Role >= UserRole.Admin && employeeEntity.CompanyId != this._userContext.CompanyId)
        {
            throw new UnauthorizedAccessException("Company ID mismatch");
        }
        return _mapper.EntityToModel(employeeEntity);
    }

    public async Task<List<EmployeeModel>> GetAll()
    {
        List<EmployeeEntity> employeeEntities;
        if (this._userContext.IsSuperAdmin)
        {
            employeeEntities = await this._repository.GetAll();
        }
        else
        {
            Console.WriteLine(this._userContext.Role);
            employeeEntities = await this._repository.GetAllByCompanyID(this._userContext.CompanyId);
        }
        return this._mapper.EntityListToModel(employeeEntities);
    }

    public async Task<bool> Update(EmployeeModel model)
    {

        if (!this._userContext.IsSuperAdmin && model.CompanyId != this._userContext.CompanyId)
        {
            throw new UnauthorizedAccessException("Company ID mismatch");
        }

        if (this._userContext.Role < UserRole.Admin && this._userContext.EmployeeId != model.Id)
        {
            throw new UnauthorizedAccessException("Employe ID mismatch");
        }

        if (!await this.ExistsById(model.Id))
        {
            throw new Exception($"Employee with Id: {model.Id} does NOT exist!");
        }

        return await this._repository.Update(_mapper.ModelToEntity(model));
    }

    public async Task<bool> Delete(int id)
    {
        var employeeEntity = await this._repository.GetById(id);
        if (employeeEntity == null)
        {
            throw new Exception($"Employee with Id: {id} does NOT exist!");
        }

        if (!this._userContext.IsSuperAdmin && employeeEntity.CompanyId != this._userContext.CompanyId)
        {
            throw new UnauthorizedAccessException("Company ID mismatch");
        }

        return await this._repository.Delete(id);
    }
}
