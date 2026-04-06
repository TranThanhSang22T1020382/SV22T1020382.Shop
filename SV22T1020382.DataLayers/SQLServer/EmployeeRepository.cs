using Dapper;
using SV22T1020382.DataLayers.Interfaces;
using SV22T1020382.Models.Common;
using SV22T1020382.Models.HR;

namespace SV22T1020382.DataLayers.SQLServer
{
    public class EmployeeRepository : BaseRepository, IEmployeeRepository
    {
        public EmployeeRepository(string connectionString) : base(connectionString)
        {
        }

        public async Task<PagedResult<Employee>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Employee>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string searchValue = $"%{input.SearchValue}%";

                string countSql = @"SELECT COUNT(*)
                                    FROM Employees
                                    WHERE FullName LIKE @searchValue";

                result.RowCount = await connection.ExecuteScalarAsync<int>(
                    countSql,
                    new { searchValue }
                );

                string dataSql = @"SELECT *
                                   FROM Employees
                                   WHERE FullName LIKE @searchValue
                                   ORDER BY FullName
                                   OFFSET @offset ROWS
                                   FETCH NEXT @pageSize ROWS ONLY";

                result.DataItems = (await connection.QueryAsync<Employee>(
                    dataSql,
                    new
                    {
                        searchValue,
                        offset = input.Offset,
                        pageSize = input.PageSize
                    })).ToList();
            }

            return result;
        }

        public async Task<Employee?> GetAsync(int id)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string sql = @"SELECT *
                               FROM Employees
                               WHERE EmployeeID = @id";

                return await connection.QueryFirstOrDefaultAsync<Employee>(
                    sql,
                    new { id }
                );
            }
        }

        public async Task<int> AddAsync(Employee data)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string sql = @"INSERT INTO Employees
                   (FullName, BirthDate, Email, Phone, Address, Photo, IsWorking)
                   VALUES
                   (@FullName, @BirthDate, @Email, @Phone, @Address, @Photo, @IsWorking);
                   SELECT SCOPE_IDENTITY();";

                return Convert.ToInt32(await connection.ExecuteScalarAsync(
                    sql,
                    data
                ));
            }
        }

        public async Task<bool> UpdateAsync(Employee data)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string sql = @"UPDATE Employees
                       SET FullName = @FullName,
                           BirthDate = @BirthDate,
                           Email = @Email,
                           Phone = @Phone,
                           Address = @Address,
                           Photo = @Photo,
                           IsWorking = @IsWorking
                       WHERE EmployeeID = @EmployeeID";

                int rows = await connection.ExecuteAsync(sql, data);
                return rows > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string sql = @"DELETE FROM Employees
                               WHERE EmployeeID = @id";

                int rows = await connection.ExecuteAsync(sql, new { id });
                return rows > 0;
            }
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string sql = @"SELECT COUNT(*)
                               FROM Orders
                               WHERE EmployeeID = @id";

                int count = await connection.ExecuteScalarAsync<int>(
                    sql,
                    new { id }
                );

                return count > 0;
            }
        }

        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string sql = @"SELECT COUNT(*)
                               FROM Employees
                               WHERE Email = @email
                               AND EmployeeID <> @id";

                int count = await connection.ExecuteScalarAsync<int>(
                    sql,
                    new { email, id }
                );

                return count == 0;
            }
        }

        public Task<bool> IsUsed(int id)
        {
            throw new NotImplementedException();
        }
    }
}