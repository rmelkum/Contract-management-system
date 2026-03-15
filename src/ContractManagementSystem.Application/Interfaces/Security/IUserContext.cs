using ContractManagementSystem.Domain.Enums;

namespace  ContractManagementSystem.Application.Interfaces.Security;

public interface IUserContext
{
    int EmployeeId { get; }
    int CompanyId { get; }
    UserRole Role { get; }
    bool IsAdmin { get; }
    bool IsSuperAdmin { get; }
}