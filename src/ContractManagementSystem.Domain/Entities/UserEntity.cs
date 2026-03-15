namespace ContractManagementSystem.Domain.Entities;

public class UserEntity
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public int RoleId { get; set; }
    public int EmployeeId { get; set; }
}