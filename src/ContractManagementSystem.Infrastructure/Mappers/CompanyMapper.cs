using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Application.Models;
using ContractManagementSystem.Application.Interfaces.Mappers;

namespace ContractManagementSystem.Domain.Mappers;

public class CompanyMapper : ICompanyMapper
{

    public CompanyEntity ModelToEntity(CompanyModel model)
    {
        return new CompanyEntity
        {
            Id = model.Id,
            Name = model.Name,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber
        };
    }

    public CompanyModel EntityToModel(CompanyEntity entity)
    {
        return new CompanyModel
        {
            Id = entity.Id,
            Name = entity.Name,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber
        };
    }

    public CompanyResponseDTO ModelToDto(CompanyModel model)
    {
        return new CompanyResponseDTO
        {
            Id = model.Id,
            Name = model.Name,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber
        };
    }

    public CompanyModel DtoToModel(CompanyRequestDTO dto)
    {
        return new CompanyModel
        {
            Name = dto.Name,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber
        };
    }

    public List<CompanyModel> EntityListToModel(List<CompanyEntity> entities)
    {
        List<CompanyModel> companyModels = new List<CompanyModel>();

        foreach (var entity in entities)
        {
            companyModels.Add(this.EntityToModel(entity));
        }
        
        return companyModels;
    }

    public AllCompaniesResponseDTO ModelListToDto(List<CompanyModel> companyModels)
    {
        List<CompanyResponseDTO> allDtoCompanies = new List<CompanyResponseDTO>();
        foreach (var item in companyModels)
        {
            var newDto = this.ModelToDto(item);
            allDtoCompanies.Add(newDto);
        }
        return new AllCompaniesResponseDTO
        {
            companies = allDtoCompanies
        };
    }
}
