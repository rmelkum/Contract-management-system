namespace ContractManagementSystem.Application.Models;

public class EmployeeModel
{
    public int Id { get; set; }
    public required string Firstname { get; set; }
    public required string Lastname { get; set; } 
    public int CompanyId { get; set; }
}