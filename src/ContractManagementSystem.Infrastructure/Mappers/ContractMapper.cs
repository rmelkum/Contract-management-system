using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Application.Models;
using ContractManagementSystem.Application.Interfaces.Mappers;


namespace ContractManagementSystem.Domain.Mappers;

public class ContractMapper : IContractMapper
{

    public ContractEntity ModelToEntity(ContractModel model)
    {
        return new ContractEntity
        {
            Id = model.Id,
            EmployeeId = model.EmployeeId,
            Position = model.Position,
            Description = model.Description,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Wage = model.Wage
        };
    }

    public ContractModel EntityToModel(ContractEntity entity)
    {
        return new ContractModel
        {
            Id = entity.Id,
            EmployeeId = entity.EmployeeId,
            Position = entity.Position,
            Description = entity.Description,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            Wage = entity.Wage
        };
    }

    public ContractResponseDTO ModelToDto(ContractModel model)
    {
        return new ContractResponseDTO
        {
            Id = model.Id,
            EmployeeId = model.EmployeeId,
            Position = model.Position,
            Description = model.Description,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Wage = model.Wage
        };
    }

    public ContractModel DtoToModel(ContractRequestDTO dto)
    {
        return new ContractModel
        {
            EmployeeId = dto.EmployeeId,
            Position = dto.Position,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Wage = dto.Wage
        };
    }

    public List<ContractModel> EntityListToModel(List<ContractEntity> entities)
    {
        List<ContractModel> contractModels = new List<ContractModel>();

        foreach (var entity in entities)
        {
            contractModels.Add(this.EntityToModel(entity));
        }
        return contractModels;
    }
    
    public AllContractsResponseDTO ModelListToDto(List<ContractModel> contractModels)
    {
        List<ContractResponseDTO> allDtoContracts = new List<ContractResponseDTO>();
        foreach (var item in contractModels)
        {
            var newDto = this.ModelToDto(item);
            allDtoContracts.Add(newDto);
        }
        return new AllContractsResponseDTO
        {
            contracts = allDtoContracts
        };
    }

}
