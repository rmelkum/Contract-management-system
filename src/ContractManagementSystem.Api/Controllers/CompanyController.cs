using Microsoft.AspNetCore.Mvc;
using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Application.Interfaces.Services;
using ContractManagementSystem.Application.Interfaces.Mappers;
using ContractManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace ContractManagementSystem.Controllers;

[Authorize]
[ApiController]
[Route("api/companies")]
public class CompanyController : ControllerBase
{
    private readonly ICompanyService _service;
    private readonly ICompanyMapper _mapper;

    public CompanyController(ICompanyService service, ICompanyMapper mapper)
    {
        this._service = service;
        this._mapper = mapper;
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

    [Authorize(Roles = nameof(UserRole.SuperAdmin))]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var allCompanies = await this._service.GetAll();
            var allCompaniesDto = this._mapper.ModelListToDto(allCompanies);
            return Ok(allCompaniesDto);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.SuperAdmin)}")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CompanyRequestDTO companyDto)
    {
        try
        {
            var model = _mapper.DtoToModel(companyDto);
            model.Id = id;
            await this._service.Update(model);
            return NoContent();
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

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.SuperAdmin)}")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await this._service.Delete(id);
            return NoContent();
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
}
