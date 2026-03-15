using System.Net.Http.Json;
using ContractManagementSystem.Blazor.Interfaces;
using ContractManagementSystem.Blazor.Dtos;
using System.Net.Http.Json;

namespace ContractManagementSystem.Blazor.Service;

public class CompanyApiService : ICompanyApiService
{
    private readonly HttpClient _httpClient;

    public CompanyApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> DeleteCompany(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/companies/{id}");

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Failed to delete company with id {id}. Status code: {response.StatusCode}");
        }
        return true;
    }

    public async Task<GetAllCompanyResponseDto> GetAllCompanies()
    {
        var allCompanies = await _httpClient.GetFromJsonAsync<GetAllCompanyResponseDto>("api/companies");

        if (allCompanies is null)
        {
            throw new Exception("Failed to load companies. API returned null.");
        }
        return allCompanies;
    }

    public async Task<GetCompanyResponseDto> GetCompanyById(int id)
    {
        var company = await _httpClient.GetFromJsonAsync<GetCompanyResponseDto>($"api/companies/{id}");

        if (company is null)
        {
            throw new Exception($"Company with id {id} was not found or API returned null.");
        }
        return company;
    }

    public async Task<bool> UpdateCompany(int id, PutCompanyRequestDto companyDto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/companies/{id}", companyDto);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Failed to update company with id {id}. Status code: {response.StatusCode}");
        }
        return true;
    }
}