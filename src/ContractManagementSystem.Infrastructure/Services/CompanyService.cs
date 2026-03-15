using ContractManagementSystem.Application.Models;
using ContractManagementSystem.Application.Interfaces.Services;
using ContractManagementSystem.Application.Interfaces.Repositories;
using ContractManagementSystem.Application.Interfaces.Mappers;
using ContractManagementSystem.Application.Interfaces.Security;
using ContractManagementSystem.Domain.Entities;


namespace ContractManagementSystem.Infrastructure.Services;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _repository;
    private readonly ICompanyMapper _mapper;
    private readonly IUserContext _userContext;

    public CompanyService(ICompanyRepository repository, ICompanyMapper mapper, IUserContext userContext)
    {
        this._repository = repository;
        this._mapper = mapper;
        this._userContext = userContext;
    }

    public async Task<bool> ExistsById(int id)
    {
        return await this._repository.ExistsById(id);
    }

    public async Task<bool> ExistsByName(string name)
    {
        return await this._repository.ExistsByName(name);
    }

    public async Task<CompanyModel?> GetById(int id)
    {
        if (!this._userContext.IsSuperAdmin && id != this._userContext.CompanyId)
        {
            throw new UnauthorizedAccessException("Company ID mismatch");
        }
        
        var entity = await _repository.GetById(id);
        if (entity == null)
        {
            return null;
        }

        return _mapper.EntityToModel(entity);
    }

    public async Task<List<CompanyModel>> GetAll()
    {
        List<CompanyEntity> companyEntities =await this._repository.GetAll();
        return this._mapper.EntityListToModel(companyEntities);
    }

    public async Task<bool> Update(CompanyModel company)
    {
        if(!this._userContext.IsSuperAdmin && company.Id != this._userContext.CompanyId)
        {
            throw new UnauthorizedAccessException("Company ID mismatch");
        }
        if (!await this.ExistsById(company.Id))
        {
            throw new Exception($"Company with Id: {company.Id} does NOT exist!");
        }
        return await this._repository.Update(_mapper.ModelToEntity(company));
    }
    
    public async Task<bool> Delete(int id)
    {
        if(!this._userContext.IsSuperAdmin && this._userContext.CompanyId != id)
        {
            throw new UnauthorizedAccessException("Company ID mismatch");
        }
        if (!await this.ExistsById(id))
        {
            throw new Exception($"Company with Id: {id} does NOT exist!");
        }
        return await this._repository.Delete(id);
    }
}
