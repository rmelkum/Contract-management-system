using System.ComponentModel.DataAnnotations;

namespace ContractManagementSystem.Application.DTOs;

public class EmployeeResponseDTO
{
    public int Id { get; set; }
    [Required]
    [StringLength(100)]
    public string Firstname { get; set; } = null!;
    [Required]
    [StringLength(100)]
    public string Lastname { get; set; } = null!;
    [Required]
    public int CompanyId { get; set; }
}    