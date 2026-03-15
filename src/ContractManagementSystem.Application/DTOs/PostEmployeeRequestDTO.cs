using System.ComponentModel.DataAnnotations;

namespace ContractManagementSystem.Application.DTOs;

public class PostEmployeeRequestDTO
{
    [Required]
    public required EmployeeRequestDTO Employee { get; set; }
    [Required]
    public int CompanyId { get; set; }
    [Required]
    public required LoginRequestDTO Login { get; set; }

}
