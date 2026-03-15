using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Application.Models;

namespace ContractManagementSystem.Application.Interfaces.Mappers;

public interface IEmployeeMapper
{
    EmployeeEntity ModelToEntity(EmployeeModel model);
    EmployeeModel EntityToModel(EmployeeEntity entity);
    EmployeeResponseDTO ModelToDto(EmployeeModel model);
    EmployeeModel DtoToModel(EmployeeRequestDTO dto);
    List<EmployeeModel> EntityListToModel(List<EmployeeEntity> entities);
    AllEmployeesResponseDTO ModelListToDto(List<EmployeeModel> companyModels);


}
