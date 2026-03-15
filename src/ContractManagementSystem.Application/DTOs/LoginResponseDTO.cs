using ContractManagementSystem.Domain.Enums;

namespace ContractManagementSystem.Application.DTOs;

public class LoginResponseDTO
{
    public int EmployeeId { get; set; }
    public int CompanyId { get; set; }
    public UserRole Role { get; set; }
    public required string AccessToken { get; set; }
}
