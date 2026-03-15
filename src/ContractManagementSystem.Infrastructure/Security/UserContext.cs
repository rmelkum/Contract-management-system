using System.Security.Claims;
using ContractManagementSystem.Domain.Enums;
using ContractManagementSystem.Application.Interfaces.Security;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;


namespace ContractManagementSystem.Infrastructure.Security;

public class UserContext : IUserContext
{
    public int EmployeeId { get;}
    public int CompanyId { get; }
    public UserRole Role { get; }
    public bool IsAdmin => Role == UserRole.Admin;
    public bool IsSuperAdmin => Role == UserRole.SuperAdmin;

public UserContext(IHttpContextAccessor accessor)
{
        var user = accessor.HttpContext?.User!;
        this.EmployeeId = int.Parse(user.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
        this.CompanyId  = int.Parse(user.FindFirstValue("companyId")!);
        this.Role = Enum.Parse<UserRole>(user.FindFirstValue("role")!);
}
}