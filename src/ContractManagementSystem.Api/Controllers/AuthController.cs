using Microsoft.AspNetCore.Mvc;
using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Application.Interfaces.Services;
using ContractManagementSystem.Application.Interfaces.Mappers;

namespace ContractManagementSystem.Controllers;


[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserMapper _authMapper;
    

    public AuthController(IAuthService authService,IUserMapper authMapper)
    {
        this._authService = authService;
        this._authMapper = authMapper;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDTO dto)
    {
        try
        {
            var model = _authMapper.ToRegisterModel(dto);
            await _authService.Register(model);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDTO dto)
    {
        try
        {
            var model = _authMapper.ToLoginModel(dto);

            var result = await _authService.Login(model);

            return Ok(new LoginResponseDTO
            {
                EmployeeId = result.EmployeeId,
                CompanyId = result.CompanyId,
                Role = result.Role,
                AccessToken = result.AccessToken
            });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
