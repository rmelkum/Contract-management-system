using Microsoft.AspNetCore.Mvc;
using ContractManagementSystem.Application.DTOs;
using ContractManagementSystem.Application.Interfaces.Services;
using ContractManagementSystem.Application.Interfaces.Mappers;
using ContractManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using ContractManagementSystem.Application.Models;

namespace ContractManagementSystem.Controllers;

[Authorize]
[ApiController]
[Route("api/contracts")]
public class ContractController : ControllerBase
{
    private readonly IContractService _service;
    private readonly IContractMapper _mapper;

    public ContractController(IContractService service, IContractMapper mapper)
    {
        this._service = service;
        this._mapper = mapper;
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.SuperAdmin)}")]
    [HttpPost]
    public async Task<IActionResult> Add(ContractRequestDTO contractDto)
    {
        try
        {
            var model = this._mapper.DtoToModel(contractDto);
            var newModel = await this._service.Add(model);
            return Ok(this._mapper.ModelToDto(newModel));
        }
        catch(KeyNotFoundException ex)
        {
            return BadRequest(ex.Message);
        }
        catch(UnauthorizedAccessException)
        {
            return Forbid();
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
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var allContracts = await _service.GetAll();
            var allContractsDto = this._mapper.ModelListToDto(allContracts);
            return Ok(allContractsDto);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.SuperAdmin)}")]
    [HttpGet("search")]
    public async Task<IActionResult> GetByPosition(string? position, string? firstname, string? lastname)
    {
        try
        {
            List<ContractModel> results;

            if (position != null)
            {
                results = await _service.GetByPosition(position);
            }
            else if (firstname != null)
                results = await _service.GetByFirstName(firstname);
            else if (lastname != null)
                results = await _service.GetByLastName(lastname);
            else
                return BadRequest("Provide position or firstname or lastname.");

            var dtoList = results.Select(x => _mapper.ModelToDto(x)).ToList();
            return Ok(dtoList);
        }

        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.SuperAdmin)}")]
    [HttpPut]
    public async Task<IActionResult> Update(ContractRequestDTO contractDto)
    {
        try
        {
            await this._service.Update(_mapper.DtoToModel(contractDto));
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
