using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Application.Models;

namespace ContractManagementSystem.Application.Interfaces.Mappers;

public interface IUserMapper
{
    LoginModel ToLoginModel(LoginRequestDTO dto);

    RegisterModel ToRegisterModel(RegisterRequestDTO dto);
    UserEntity ModelToEntity(LoginModel model);
}
