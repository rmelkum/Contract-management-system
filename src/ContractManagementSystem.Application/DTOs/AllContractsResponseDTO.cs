namespace ContractManagementSystem.Application.DTOs;

public class AllContractsResponseDTO
{
    public List<ContractResponseDTO> contracts { get; set; } = new List<ContractResponseDTO>();
}