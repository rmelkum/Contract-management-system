using Microsoft.AspNetCore.Mvc;
using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Application.Interfaces.Services;
using ContractManagementSystem.Application.Interfaces.Mappers;
using ContractManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace ContractManagementSystem.Controllers;

[Authorize]
[ApiController]
[Route("api/employees")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _service;
    private readonly IEmployeeMapper _mapper;
    private readonly IUserMapper _userMapper;

    public EmployeeController(IEmployeeService service, IEmployeeMapper mapper, IUserMapper userMapper)
    {
        this._service = service;
        this._mapper = mapper;
        this._userMapper = userMapper;
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.SuperAdmin)}")]
    [HttpPost]
    public async Task<IActionResult> Add(PostEmployeeRequestDTO employeeDto)
    {
        try
        {
            var employee = this._mapper.DtoToModel(employeeDto.Employee);
            var user = this._userMapper.ToLoginModel(employeeDto.Login);
            var newModel = await this._service.Add(employeeDto.CompanyId, employee, user);
            return Ok(this._mapper.ModelToDto(newModel));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var dto = await this._service.GetById(id);
            if (dto == null)
            {
                return NotFound();
            }
            return Ok(dto);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        Console.WriteLine("I am inside controller's method");
        try
        {
        
            var allEmployees = await this._service.GetAll();
            var allEmployeesDto = this._mapper.ModelListToDto(allEmployees);
            
            return Ok(allEmployeesDto);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut]
    public async Task<IActionResult> Update(EmployeeRequestDTO employeeDto)
    {
        try
        {
            await this._service.Update(_mapper.DtoToModel(employeeDto));
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.SuperAdmin)}")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await this._service.Delete(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
