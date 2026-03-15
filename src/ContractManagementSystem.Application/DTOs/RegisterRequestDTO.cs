using System.ComponentModel.DataAnnotations;

namespace ContractManagementSystem.Application.DTOs;

public class RegisterRequestDTO
{
    [Required]
    public required CompanyRequestDTO Company { get; set; }

    [Required]
    public required EmployeeRequestDTO Employee { get; set; }

    [Required]
    public required LoginRequestDTO Login { get; set; }
}    