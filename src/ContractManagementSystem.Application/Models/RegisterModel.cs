namespace ContractManagementSystem.Application.Models;

public class RegisterModel
{
    public required CompanyModel Company { get; set; } 
    public required EmployeeModel Employee { get; set; } 
    public required LoginModel Login { get; set; }

}