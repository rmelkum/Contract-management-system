namespace ContractManagementSystem.Application.Interfaces.Services;

public interface IPasswordService
{
    string HashPassword(string rawPassword);
    bool Verify(string rawPassword, string passwordHash);
}