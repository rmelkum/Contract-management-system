namespace ContractManagementSystem.Blazor.Dtos;

public class GetAllCompanyResponseDto
{
    public List<GetCompanyResponseDto> companies{ get; set; } = new List<GetCompanyResponseDto>();
}