using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Application.Models;
using ContractManagementSystem.Application.Interfaces.Mappers;
using ContractManagementSystem.Domain.Enums;

namespace ContractManagementSystem.Domain.Mappers;


public class UserMapper : IUserMapper
{
    private readonly ICompanyMapper _companyMapper;
    private readonly IEmployeeMapper _employeeMapper;

    public UserMapper(ICompanyMapper companyMapper, IEmployeeMapper employeeMapper)
    {
        _companyMapper = companyMapper;
        _employeeMapper = employeeMapper;
    }

    public LoginModel ToLoginModel(LoginRequestDTO dto)
    {
        return new LoginModel
        {
            Username = dto.Username,
            Password = dto.Password
        };
    }

    public RegisterModel ToRegisterModel(RegisterRequestDTO dto)
    {
        return new RegisterModel
        {
            Company = _companyMapper.DtoToModel(dto.Company),
            Employee = _employeeMapper.DtoToModel(dto.Employee),
            Login = ToLoginModel(dto.Login)
        };
    }

    public UserEntity ModelToEntity(LoginModel model)
    {
        return new UserEntity
        {
            Username = model.Username,
            PasswordHash = model.Password,
            RoleId = (int)UserRole.None,
            EmployeeId = 0
        };
    }
}
