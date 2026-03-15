using System.ComponentModel.DataAnnotations;

namespace ContractManagementSystem.Application.DTOs;

public class EmployeeRequestDTO
{
    [Required]
    [StringLength(100)]
    public required string Firstname { get; set; } 
    [Required]
    [StringLength(100)]
    public required string Lastname { get; set; } 
}
