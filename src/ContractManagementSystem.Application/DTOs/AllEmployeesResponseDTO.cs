namespace ContractManagementSystem.Application.DTOs;

public class AllEmployeesResponseDTO
{
    public List<EmployeeResponseDTO> employees { get; set; } = new List<EmployeeResponseDTO>();
}