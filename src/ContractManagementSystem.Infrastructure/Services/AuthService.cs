using ContractManagementSystem.Application.Models;
using ContractManagementSystem.Application.Interfaces.Services;
using ContractManagementSystem.Application.Interfaces.Repositories;
using ContractManagementSystem.Application.Interfaces.Mappers;
using ContractManagementSystem.Domain.Enums;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace ContractManagementSystem.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ICompanyMapper _companyMapper;
    private readonly IEmployeeMapper _employeeMapper;
    private readonly IUserMapper _userMapper;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUserRepository userRepository,
        IEmployeeRepository employeeRepository,
        ICompanyMapper companyMapper,
        IEmployeeMapper employeeMapper,
        IUserMapper userMapper,
        IPasswordService passwordService,
        ITokenService tokenService
    )
    {
        this._userRepository = userRepository;
        this._employeeRepository = employeeRepository;
        this._companyMapper = companyMapper;
        this._employeeMapper = employeeMapper;
        this._userMapper = userMapper;
        this._passwordService = passwordService;
        this._tokenService = tokenService;
    }

    public async Task Register(RegisterModel model)
    {
        bool exist = await this._userRepository.ExistsByUsername(model.Login.Username);
        if (exist)
        {
            throw new Exception($"User with Username: {model.Login.Username} already exists!");
        }

        var companyEntity = this._companyMapper.ModelToEntity(model.Company);
        var employeeEntity = this._employeeMapper.ModelToEntity(model.Employee);
        var userEntity = this._userMapper.ModelToEntity(model.Login);
        userEntity.PasswordHash = this._passwordService.HashPassword(model.Login.Password);
        userEntity.RoleId = (int)UserRole.Admin;

        await this._userRepository.Add(companyEntity, employeeEntity, userEntity);
    }

    public async Task<LoginResultModel> Login(LoginModel model)
    {
        var userEntity = await this._userRepository.GetByUsername(model.Username);
        if (userEntity == null)
        {
            throw new Exception("Incorrect login credentials!");
        }

        bool ok = this._passwordService.Verify(model.Password, userEntity.PasswordHash);
        if (!ok)
        {
            throw new Exception("Incorrect login credentials!");
        }

        var employeeEntity = await this._employeeRepository.GetById(userEntity.EmployeeId);
        var accessToken = _tokenService.GenerateToken([
            new Claim(JwtRegisteredClaimNames.Sub, userEntity.EmployeeId.ToString()),
            new Claim("companyId", employeeEntity!.CompanyId.ToString()),
            new Claim("role", ((UserRole)userEntity.RoleId).ToString())
        ]);

        return new LoginResultModel()
        {
            EmployeeId = employeeEntity!.Id,
            CompanyId = employeeEntity!.CompanyId,
            Role = (UserRole)userEntity.RoleId,
            AccessToken = accessToken
        };
    }
}
