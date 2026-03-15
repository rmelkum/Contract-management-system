using Microsoft.Data.SqlClient;
using ContractManagementSystem.Domain.Entities;
using ContractManagementSystem.Domain.Configurations;
using Microsoft.Extensions.Options;
using ContractManagementSystem.Application.Interfaces.Repositories;

namespace ContractManagementSystem.Domain.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DbOptions _dbConfig;

    public UserRepository(IOptions<DbOptions> dbConfig)
    {
        this._dbConfig = dbConfig.Value;
    }

    public async Task<bool> ExistsByUsername(string username)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(this._dbConfig.ConnectionString))
            {
                await conn.OpenAsync();

                string query = "SELECT COUNT(*) FROM [User] WHERE Username = @Username;";

                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    int count = (int)(await cmd.ExecuteScalarAsync())!;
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
    public async Task Add(CompanyEntity company, EmployeeEntity employee, UserEntity user)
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
                        string query = "INSERT INTO Company ([Name], Email, PhoneNumber) OUTPUT INSERTED.Id VALUES (@Name, @Email, @PhoneNumber);";
                        await using (SqlCommand cmd = new SqlCommand(query, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Name", company.Name);
                            cmd.Parameters.AddWithValue("@Email", company.Email);
                            cmd.Parameters.AddWithValue("@PhoneNumber", company.PhoneNumber);
                            company.Id = (int)(await cmd.ExecuteScalarAsync())!;
                        }

                        query = "INSERT INTO Employee(Firstname,Lastname,CompanyId) OUTPUT INSERTED.Id VALUES (@Firstname,@Lastname, @CompanyId);";
                        await using (SqlCommand cmd = new SqlCommand(query, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Firstname", employee.Firstname);
                            cmd.Parameters.AddWithValue("@Lastname", employee.Lastname);
                            cmd.Parameters.AddWithValue("@CompanyId", company.Id);
                            employee.Id = (int)(await cmd.ExecuteScalarAsync())!;

                        }

                        query = "INSERT INTO [User](Username,PasswordHash,RoleId,EmployeeId) VALUES(@Username, @PasswordHash, @RoleId, @EmployeeId)";
                        int rowsAffected;
                        await using (SqlCommand cmd = new SqlCommand(query, conn, tx))
                        {
                            cmd.Parameters.AddWithValue(@"Username", user.Username);
                            cmd.Parameters.AddWithValue(@"PasswordHash", user.PasswordHash);
                            cmd.Parameters.AddWithValue(@"RoleId", user.RoleId);
                            cmd.Parameters.AddWithValue(@"EmployeeId", employee.Id);
                            rowsAffected = await cmd.ExecuteNonQueryAsync();
                        }
                        if (rowsAffected == 0)
                        {
                            await tx.RollbackAsync();
                            throw new Exception("Failed to insert into User table!");
                        }

                        await tx.CommitAsync();
                    }
                    catch (SqlException)
                    {
                        await tx.RollbackAsync();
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

    public async Task<EmployeeEntity> AddByCompanyId(int companyId, EmployeeEntity employee, UserEntity user)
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
                        string query = "INSERT INTO Employee(Firstname,Lastname,CompanyId) OUTPUT INSERTED.Id VALUES (@Firstname,@Lastname, @CompanyId);";
                        await using (SqlCommand cmd = new SqlCommand(query, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Firstname", employee.Firstname);
                            cmd.Parameters.AddWithValue("@Lastname", employee.Lastname);
                            cmd.Parameters.AddWithValue("@CompanyId", companyId);
                            employee.Id = (int)(await cmd.ExecuteScalarAsync())!;

                        }

                        query = "INSERT INTO [User](Username,PasswordHash,RoleId,EmployeeId) VALUES(@Username, @PasswordHash, @RoleId, @EmployeeId)";
                        int rowsAffected;
                        await using (SqlCommand cmd = new SqlCommand(query, conn, tx))
                        {
                            cmd.Parameters.AddWithValue(@"Username", user.Username);
                            cmd.Parameters.AddWithValue(@"PasswordHash", user.PasswordHash);
                            cmd.Parameters.AddWithValue(@"RoleId", user.RoleId);
                            cmd.Parameters.AddWithValue(@"EmployeeId", employee.Id);
                            rowsAffected = await cmd.ExecuteNonQueryAsync();
                        }
                        if (rowsAffected == 0)
                        {
                            await tx.RollbackAsync();
                            throw new Exception("Failed to insert into User table!");
                        }

                        await tx.CommitAsync();
                        return employee;
                    }
                    catch (SqlException)
                    {
                        await tx.RollbackAsync();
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

    public async Task<UserEntity?> GetByUsername(string username)
    {
        try
        {
            await using (SqlConnection conn = new SqlConnection(_dbConfig.ConnectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM [User] WHERE Username = @Username ";
                await using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new UserEntity
                            {
                                Id = (int)reader["Id"],
                                Username = (string)reader["Username"],
                                PasswordHash = (string)reader["PasswordHash"],
                                RoleId = (int)reader["RoleId"],
                                EmployeeId = (int)reader["EmployeeId"]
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
}
