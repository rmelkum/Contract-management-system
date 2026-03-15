namespace ContractManagementSystem.Application.Models;

public class ContractModel
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public required string Position { get; set; } 
    public required string Description { get; set; } 
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Wage { get; set; }

}