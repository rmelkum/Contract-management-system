using System.ComponentModel.DataAnnotations;

namespace ContractManagementSystem.Application.DTOs;
public class ContractRequestDTO
{

    [Required]
    public int EmployeeId { get; set; }
    [Required]
    [StringLength(100)]
    public string Position { get; set; } = null!;
    [Required]
    [StringLength(512)]
    public string Description { get; set; } = null!;
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public DateTime EndDate { get; set; }
    [Required]
    [StringLength(100)]
    public int Wage { get; set; }
}