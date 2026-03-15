namespace ContractManagementSystem.Domain.Entities;

public class ContractEntity
{
    public int Id {get;set;}
    public int EmployeeId {get;set;}
    public string Position { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime StartDate {get;set;}
    public DateTime EndDate {get;set;}
    public int Wage {get;set;}

}