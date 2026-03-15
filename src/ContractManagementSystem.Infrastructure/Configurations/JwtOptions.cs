namespace ContractManagementSystem.Domain.Configurations;


public class JwtOptions
{
    public required string Key { get; set; }
    public int ExpirationInMinutes { get; set; }
}
