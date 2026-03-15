using Microsoft.Data.SqlClient;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Domain.Configurations;
using Microsoft.Extensions.Options;
using ContractManagementSystem.Application.Interfaces.Repositories;

namespace ContractManagementSystem.Domain.Repositories;

public class CompanyRepository : ICompanyRepository
{
    private readonly DbOptions _dbConfig;

    public CompanyRepository(IOptions<DbOptions> dbConfig)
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

                string query = "SELECT COUNT(*) FROM Company WHERE Id = @Id;";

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

    public async Task<bool> ExistsByName(string name)
    {
        try
        {    
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();

                string query = "SELECT COUNT(*) FROM Company WHERE [Name] = @Name;";

                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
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

    public async Task<CompanyEntity> Add(CompanyEntity company)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "INSERT INTO Company ([Name], Email, PhoneNumber) OUTPUT INSERTED.Id VALUES (@Name, @Email, @PhoneNumber);";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", company.Name);
                    cmd.Parameters.AddWithValue("@Email", company.Email);
                    cmd.Parameters.AddWithValue("@PhoneNumber", company.PhoneNumber);
                    company.Id = (int)cmd.ExecuteScalar();
                    return new CompanyEntity
                    {
                        Id = company.Id,
                        Name = company.Name,
                        Email = company.Email,
                        PhoneNumber = company.PhoneNumber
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

    public async Task<CompanyEntity?> GetById(int id)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Company WHERE Id = @Id";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new CompanyEntity
                            {
                                Id = (int)reader["Id"],
                                Name = (string)reader["Name"],
                                Email = (string)reader["Email"],
                                PhoneNumber = (string)reader["PhoneNumber"]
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

    public async Task<List<CompanyEntity>> GetAll()
    {
        try
        {
            List<CompanyEntity> companies = new List<CompanyEntity>();
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Company";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    await using (SqlDataReader reader =await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            companies.Add(new CompanyEntity
                            {
                                Id = (int)reader["Id"],
                                Name = (string)reader["Name"],
                                Email = (string)reader["Email"],
                                PhoneNumber = (string)reader["PhoneNumber"]
                            });
                        }
                        return companies;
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

    public async Task<bool> Update(CompanyEntity company)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "Update Company SET [Name] = @Name , Email = @Email, PhoneNumber = @PhoneNumber WHERE Id = @Id;";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", company.Name);
                    cmd.Parameters.AddWithValue("@Email", company.Email);
                    cmd.Parameters.AddWithValue("@PhoneNumber", company.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Id", company.Id);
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
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();

                await using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        string query = "DELETE FROM Employee WHERE CompanyId = @Id;";

                        await using (SqlCommand cmd = new SqlCommand(query, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Id", id);
                            await cmd.ExecuteNonQueryAsync();
                        }

                        query = "DELETE FROM Company WHERE Id = @Id;";
                        int companyRows;
                        await using (SqlCommand cmd = new SqlCommand(query, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Id", id);
                            companyRows = await cmd.ExecuteNonQueryAsync();
                        }

                        if (companyRows == 0)
                        {
                            await tx.RollbackAsync();
                            return false;
                        }

                        await tx.CommitAsync();
                        return true;
                    }
                    catch (SqlException)
                    {
                        await tx.RollbackAsync();
                        throw;
                    }
                }
            }
        }
        catch(SqlException ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
