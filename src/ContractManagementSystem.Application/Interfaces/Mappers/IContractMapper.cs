using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Application.Models;

namespace ContractManagementSystem.Application.Interfaces.Mappers;

public interface IContractMapper
{
    ContractEntity ModelToEntity(ContractModel model);
    ContractModel EntityToModel(ContractEntity entity);
    ContractResponseDTO ModelToDto(ContractModel model);
    ContractModel DtoToModel(ContractRequestDTO dto);
    List<ContractModel> EntityListToModel(List<ContractEntity> entities);
    AllContractsResponseDTO ModelListToDto(List<ContractModel> companyModels);

}
