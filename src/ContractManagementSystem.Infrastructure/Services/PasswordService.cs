using ContractManagementSystem.Application.Interfaces.Services;

namespace ContractManagementSystem.Infrastructure.Services;

public class PasswordService : IPasswordService
{
    public string HashPassword(string rawPassword)
    {
        return BCrypt.Net.BCrypt.HashPassword(rawPassword);
    }

    public bool Verify(string rawPassword, string passwordHash)
    {
        return BCrypt.Net.BCrypt.Verify(rawPassword, passwordHash);
    }
}