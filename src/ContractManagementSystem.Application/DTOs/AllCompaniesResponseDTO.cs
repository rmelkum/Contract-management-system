namespace ContractManagementSystem.Application.DTOs;

public class AllCompaniesResponseDTO
{
    public List<CompanyResponseDTO> companies { get; set; } = new List<CompanyResponseDTO>();
}