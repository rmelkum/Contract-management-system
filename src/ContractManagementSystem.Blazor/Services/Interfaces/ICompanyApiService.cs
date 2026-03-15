using ContractManagementSystem.Blazor.Dtos;


namespace ContractManagementSystem.Blazor.Interfaces;

public interface ICompanyApiService
{
    Task<GetCompanyResponseDto> GetCompanyById(int id);
    Task<bool> UpdateCompany(int id,PutCompanyRequestDto companyDto);
    Task<GetAllCompanyResponseDto> GetAllCompanies();
    Task<bool> DeleteCompany(int id);
}