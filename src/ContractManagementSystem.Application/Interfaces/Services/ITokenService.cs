using System.Security.Claims;

namespace ContractManagementSystem.Application.Interfaces.Services;

public interface ITokenService
{
    string GenerateToken(List<Claim> claims);
}