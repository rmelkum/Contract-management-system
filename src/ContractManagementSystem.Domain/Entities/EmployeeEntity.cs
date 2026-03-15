namespace ContractManagementSystem.Domain.Entities;

public class EmployeeEntity
{
    public int Id { get; set; }
    public string Firstname { get; set; } = null!;
    public string Lastname { get; set; } = null!;
    public int CompanyId { get; set; }

}