using System.ComponentModel.DataAnnotations;

namespace ContractManagementSystem.Application.DTOs;

public class CompanyRequestDTO
{
    [Required]
    [StringLength(100)]
    public required string Name { get; set; } 
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public required string Email { get; set; }
    [Required]
    [Phone]
    [StringLength(30)]
    public required string PhoneNumber { get; set; } 
}