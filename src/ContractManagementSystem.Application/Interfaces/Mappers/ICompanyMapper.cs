using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Application.Models;

namespace ContractManagementSystem.Application.Interfaces.Mappers;

public interface ICompanyMapper
{
    CompanyEntity ModelToEntity(CompanyModel model);
    CompanyModel EntityToModel(CompanyEntity entity);
    CompanyResponseDTO ModelToDto(CompanyModel model);
    CompanyModel DtoToModel(CompanyRequestDTO dto);
    List<CompanyModel> EntityListToModel(List<CompanyEntity> entities);
    AllCompaniesResponseDTO ModelListToDto(List<CompanyModel> companyModels);
}
