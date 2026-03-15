using Microsoft.Data.SqlClient;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Domain.Configurations;
using Microsoft.Extensions.Options;
using ContractManagementSystem.Application.Interfaces.Repositories;

namespace ContractManagementSystem.Domain.Repositories;

public class ContractRepository : IContractRepository
{
    private readonly DbOptions _dbConfig;

    public ContractRepository(IOptions<DbOptions> dbConfig)
    {
        this._dbConfig = dbConfig.Value;
    }

    public async Task<bool> ExistsById(int id)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();

                string query = "SELECT COUNT(*) FROM Contract WHERE Id = @Id;";

                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public async Task<ContractEntity> Add(ContractEntity contract)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(_dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "INSERT INTO Contract(EmployeeId,Position,Description, StartDate, EndDate,Wage) OUTPUT INSERTED.Id VALUES (@EmployeeId, @Position, @Description, @StartDate, @EndDate, @Wage);";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", contract.EmployeeId);
                    cmd.Parameters.AddWithValue("@Position", contract.Position);
                    cmd.Parameters.AddWithValue("@Description", contract.Description);
                    cmd.Parameters.AddWithValue("@StartDate", contract.StartDate);
                    cmd.Parameters.AddWithValue("@EndDate", contract.EndDate);
                    cmd.Parameters.AddWithValue("@Wage", contract.Wage);
                    contract.Id = (int)cmd.ExecuteScalar();
                    return new ContractEntity
                    {
                        Id = (int)cmd.ExecuteScalar(),
                        EmployeeId = contract.EmployeeId,
                        Position = contract.Position,
                        Description = contract.Description,
                        StartDate = contract.StartDate,
                        EndDate = contract.EndDate,
                        Wage = contract.Wage
                    };
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public async Task<ContractEntity?> GetById(int id)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Contract WHERE Id = @Id ";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new ContractEntity
                            {
                                Id = (int)reader["Id"],
                                EmployeeId = (int)reader["EmployeeId"],
                                Position = (string)reader["Position"],
                                Description = (string)reader["Description"],
                                StartDate = (DateTime)reader["StartDate"],
                                EndDate = (DateTime)reader["EndDate"],
                                Wage = (int)reader["Wage"]
                            };
                        }
                    }
                    return null;
                }
            }
        }

        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public async Task<List<ContractEntity>> GetAllByEmployeeId(int employeeId)
    {
        try
        {
            List<ContractEntity> contracts = new List<ContractEntity>();
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Contract WHERE EmployeeId = @Id";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", employeeId);
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            contracts.Add(new ContractEntity
                            {
                                Id = (int)reader["Id"],
                                EmployeeId = (int)reader["EmployeeId"],
                                Position = (string)reader["Position"],
                                Description = (string)reader["Description"],
                                StartDate = (DateTime)reader["StartDate"],
                                EndDate = (DateTime)reader["EndDate"],
                                Wage = (int)reader["Wage"]
                            });
                        }
                        return contracts;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
    public async Task<List<ContractEntity>> GetAllByCompanyId(int companyId)
    {
        try
        {
            List<ContractEntity> contracts = new List<ContractEntity>();
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT c.* FROM Contract c INNER JOIN Employee e ON c.EmployeeId = e.Id WHERE e.CompanyId = @Id;";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", companyId);
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            contracts.Add(new ContractEntity
                            {
                                Id = (int)reader["Id"],
                                EmployeeId = (int)reader["EmployeeId"],
                                Position = (string)reader["Position"],
                                Description = (string)reader["Description"],
                                StartDate = (DateTime)reader["StartDate"],
                                EndDate = (DateTime)reader["EndDate"],
                                Wage = (int)reader["Wage"]
                            });
                        }
                        return contracts;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }


    public async Task<List<ContractEntity>> GetAll()
    {
        try
        {
            List<ContractEntity> contracts = new List<ContractEntity>();
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Contract";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            contracts.Add(new ContractEntity
                            {
                                Id = (int)reader["Id"],
                                EmployeeId = (int)reader["EmployeeId"],
                                Position = (string)reader["Position"],
                                Description = (string)reader["Description"],
                                StartDate = (DateTime)reader["StartDate"],
                                EndDate = (DateTime)reader["EndDate"],
                                Wage = (int)reader["Wage"]
                            });
                        }
                        return contracts;
                    }
                }
            }
        }

        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }

    }

    public async Task<bool> Update(ContractEntity contract)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "UPDATE Contract SET EmployeeId = @EmployeeId,Position = @Position,Description = @Description, StartDate = @StartDate, EndDate = @EndDate,Wage = @Wage WHERE Id = @Id;";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", contract.EmployeeId);
                    cmd.Parameters.AddWithValue("@Position", contract.Position);
                    cmd.Parameters.AddWithValue("@Description", contract.Description);
                    cmd.Parameters.AddWithValue("@StartDate", contract.StartDate);
                    cmd.Parameters.AddWithValue("@EndDate", contract.EndDate);
                    cmd.Parameters.AddWithValue("Id", contract.Id);
                    cmd.Parameters.AddWithValue("@Wage", contract.Wage);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public async Task<bool> Delete(int id)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(_dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "DELETE FROM Contract WHERE Id = @Id;";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("Id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public async Task<List<ContractEntity>> GetByPosition(string position)
    {
        try
        {
            List<ContractEntity> contracts = new List<ContractEntity>();
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Contract WHERE Position = @Position";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Position", position);
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            contracts.Add(new ContractEntity
                            {
                                Id = (int)reader["Id"],
                                EmployeeId = (int)reader["EmployeeId"],
                                Position = (string)reader["Position"],
                                Description = (string)reader["Description"],
                                StartDate = (DateTime)reader["StartDate"],
                                EndDate = (DateTime)reader["EndDate"],
                                Wage = (int)reader["Wage"]
                            });
                        }
                        return contracts;

                    }

                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public async Task<List<ContractEntity>> GetByFirstName(string firstName)
    {
        try
        {
            List<ContractEntity> contracts = new List<ContractEntity>();
            await using (SqlConnection conn = new SqlConnection(_dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT c.Id, c.EmployeeId, c.Position, c.[Description], c.StartDate, c.EndDate, c.Wage FROM Contract c JOIN Employee e ON e.Id = c.EmployeeId WHERE e.Firstname = @Firstname;";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            contracts.Add(new ContractEntity
                            {
                                Id = (int)reader["Id"],
                                EmployeeId = (int)reader["EmployeeId"],
                                Position = (string)reader["Position"],
                                Description = (string)reader["Description"],
                                StartDate = (DateTime)reader["StartDate"],
                                EndDate = (DateTime)reader["EndDate"],
                                Wage = (int)reader["Wage"]
                            });
                        }
                        return contracts;

                    }

                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public async Task<List<ContractEntity>> GetByLastName(string lastName)
    {
        try
        {
            List<ContractEntity> contracts = new List<ContractEntity>();
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string selectQuery = "SELECT c.Id, c.EmployeeId, c.Position, c.[Description], c.StartDate, c.EndDate, c.Wage FROM Contract c JOIN Employee e ON e.Id = c.EmployeeId WHERE e.Lastname = @Lastame;";
                await using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn))
                {
                    selectCmd.Parameters.AddWithValue("@SurName", lastName);
                    await using (SqlDataReader reader = await selectCmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            contracts.Add(new ContractEntity
                            {
                                Id = (int)reader["Id"],
                                EmployeeId = (int)reader["EmployeeId"],
                                Position = (string)reader["Position"],
                                Description = (string)reader["Description"],
                                StartDate = (DateTime)reader["StartDate"],
                                EndDate = (DateTime)reader["EndDate"],
                                Wage = (int)reader["Wage"]
                            });
                        }
                        return contracts;

                    }

                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
