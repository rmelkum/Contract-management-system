using System.ComponentModel.DataAnnotations;

namespace ContractManagementSystem.Application.DTOs;

public class CompanyResponseDTO
{
    public int Id { get; set; }
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = null!;
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = null!;
    [Required]
    [Phone]
    [StringLength(30)]
    public string PhoneNumber { get; set; } = null!;
}
