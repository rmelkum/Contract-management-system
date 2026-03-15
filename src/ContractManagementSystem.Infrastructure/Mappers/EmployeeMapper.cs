using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Application.Models;
using ContractManagementSystem.Application.Interfaces.Mappers;


namespace ContractManagementSystem.Domain.Mappers;
public class EmployeeMapper : IEmployeeMapper
{

    public EmployeeEntity ModelToEntity(EmployeeModel model)
    {
        return new EmployeeEntity
        {
            Id = model.Id,
            Firstname = model.Firstname,
            Lastname = model.Lastname,
            CompanyId = model.CompanyId
        };
    }

    public EmployeeModel EntityToModel(EmployeeEntity entity)
    {
        return new EmployeeModel
        {
            Id = entity.Id,
            Firstname = entity.Firstname,
            Lastname = entity.Lastname,
            CompanyId = entity.CompanyId
        };
    }

    public EmployeeResponseDTO ModelToDto(EmployeeModel model)
    {
        return new EmployeeResponseDTO
        {
            Id = model.Id,
            Firstname = model.Firstname,
            Lastname = model.Lastname,
            CompanyId = model.CompanyId
        };
    }

    public EmployeeModel DtoToModel(EmployeeRequestDTO dto)
    {
        return new EmployeeModel
        {
            Firstname = dto.Firstname,
            Lastname = dto.Lastname,
        };
    }

    public List<EmployeeModel> EntityListToModel(List<EmployeeEntity> entities)
    {
        List<EmployeeModel> employeeModels = new List<EmployeeModel>();
        foreach (var entity in entities)
        {
            employeeModels.Add(this.EntityToModel(entity));
        }
        return employeeModels;
    }

    public AllEmployeesResponseDTO ModelListToDto(List<EmployeeModel> employeeModels)
    {
        List<EmployeeResponseDTO> allDtoEmployees = new List<EmployeeResponseDTO>();
        foreach (var item in employeeModels)
        {
            var newDto = this.ModelToDto(item);
            allDtoEmployees.Add(newDto);
        }
        return new AllEmployeesResponseDTO
        {
            employees = allDtoEmployees
        };
    }
}
