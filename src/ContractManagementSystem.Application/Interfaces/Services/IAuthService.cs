using ContractManagementSystem.Application.Models;

namespace ContractManagementSystem.Application.Interfaces.Services;
public interface IAuthService
{
    Task Register(RegisterModel model);
    Task<LoginResultModel> Login(LoginModel model);
}
