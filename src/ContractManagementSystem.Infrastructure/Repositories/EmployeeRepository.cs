using Microsoft.Data.SqlClient;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Domain.Configurations;
using Microsoft.Extensions.Options;
using ContractManagementSystem.Application.Interfaces.Repositories;

namespace ContractManagementSystem.Domain.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly DbOptions _dbConfig;

    public EmployeeRepository(IOptions<DbOptions> dbConfig)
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

                string query = "SELECT COUNT(*) FROM Employee WHERE Id = @Id;";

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

    public async Task<EmployeeEntity> Add(EmployeeEntity employee)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "INSERT INTO Employee(Firstname,Lastname,CompanyId) OUTPUT INSERTED.Id VALUES (@Firstname,@Lastname, @CompanyId);";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Firstname", employee.Firstname);
                    cmd.Parameters.AddWithValue("@Surname", employee.Lastname);
                    cmd.Parameters.AddWithValue("@CompanyId", employee.CompanyId);
                    employee.Id = (int)cmd.ExecuteScalar();
                    return new EmployeeEntity
                    {
                        Id = (int)cmd.ExecuteScalar(),
                        Firstname = employee.Firstname,
                        Lastname = employee.Lastname,
                        CompanyId = employee.CompanyId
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

    public async Task<EmployeeEntity?> GetById(int id)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string selectQuery = "SELECT * FROM Employee WHERE Id = @Id ";
                await using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new EmployeeEntity
                            {
                                Id = (int)reader["Id"],
                                Firstname = (string)reader["Firstname"],
                                Lastname = (string)reader["Lastname"],
                                CompanyId = (int)reader["CompanyId"],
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

    public async Task<List<EmployeeEntity>> GetAll()
    {
        try
        {
            List<EmployeeEntity> employees = new List<EmployeeEntity>();
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Employee";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            employees.Add(new EmployeeEntity
                            {
                                Id = (int)reader["Id"],
                                Firstname = (string)reader["Firstname"],
                                Lastname = (string)reader["Lastname"],
                                CompanyId = (int)reader["CompanyId"],
                            });
                        }
                        return employees;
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

    public async Task<List<EmployeeEntity>> GetAllByCompanyID(int companyID)
    {
        try
        {
            List<EmployeeEntity> employees = new List<EmployeeEntity>();
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Employee WHERE CompanyID = @CompanyID";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CompanyID", companyID);

                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            employees.Add(new EmployeeEntity
                            {
                                Id = (int)reader["Id"],
                                Firstname = (string)reader["Firstname"],
                                Lastname = (string)reader["Lastname"],
                                CompanyId = (int)reader["CompanyId"],
                            });
                        }
                        return employees;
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

    public async Task<bool> Update(EmployeeEntity employee)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "UPDATE Employee SET [Firstname = @Firstname , Lastname = @Lastname, CompanyId = @CompanyId WHERE Id = @Id ;";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Firstname", employee.Firstname);
                    cmd.Parameters.AddWithValue("@Lastname", employee.Lastname);
                    cmd.Parameters.AddWithValue("@CompanyId", employee.CompanyId);
                    cmd.Parameters.AddWithValue("@Id", employee.Id);
                    int rowsAffected = await cmd.ExecuteNonQueryAsync();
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

                await using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        string query = "DELETE FROM Contract WHERE EmployeeId = @Id;";

                        await using (SqlCommand cmd = new SqlCommand(query, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Id", id);
                            await cmd.ExecuteNonQueryAsync();
                        }

                        query = "DELETE FROM Employee WHERE Id = @Id;";
                        int rowsAffected;
                        await using (SqlCommand cmd = new SqlCommand(query, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Id", id);
                            rowsAffected = await cmd.ExecuteNonQueryAsync();
                        }

                        if (rowsAffected == 0)
                        {
                            await tx.RollbackAsync();
                            return false;
                        }

                        await tx.CommitAsync();
                        return true;
                    }
                    catch (SqlException)
                    {
                        tx.Rollback();
                        throw;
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

