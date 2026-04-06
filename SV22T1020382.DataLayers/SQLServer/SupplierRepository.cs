using Dapper;
using SV22T1020382.DataLayers.Interfaces;
using SV22T1020382.Models.Common;
using SV22T1020382.Models.Partner;

namespace SV22T1020382.DataLayers.SQLServer
{
    public class SupplierRepository : BaseRepository, IGenericRepository<Supplier>
    {
        public SupplierRepository(string connectionString) : base(connectionString)
        {
        }

        public async Task<PagedResult<Supplier>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Supplier>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using var connection = GetConnection();
            await connection.OpenAsync();

            string searchValue = $"%{input.SearchValue}%";

            result.RowCount = await connection.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*) 
                  FROM Suppliers
                  WHERE SupplierName LIKE @searchValue",
                new { searchValue });

            result.DataItems = (await connection.QueryAsync<Supplier>(
                @"SELECT *
                  FROM Suppliers
                  WHERE SupplierName LIKE @searchValue
                  ORDER BY SupplierName
                  OFFSET @offset ROWS
                  FETCH NEXT @pageSize ROWS ONLY",
                new
                {
                    searchValue,
                    offset = input.Offset,
                    pageSize = input.PageSize
                })).ToList();

            return result;
        }

        public async Task<Supplier?> GetAsync(int id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<Supplier>(
                "SELECT * FROM Suppliers WHERE SupplierID=@id",
                new { id });
        }

        public async Task<int> AddAsync(Supplier data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return Convert.ToInt32(await connection.ExecuteScalarAsync(
                @"INSERT INTO Suppliers(SupplierName,ContactName,Phone,Email,Address,Province)
                  VALUES(@SupplierName,@ContactName,@Phone,@Email,@Address,@Province);
                  SELECT SCOPE_IDENTITY();",
                data));
        }

        public async Task<bool> UpdateAsync(Supplier data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string sql = @"UPDATE Suppliers
                   SET SupplierName = @SupplierName,
                       ContactName = @ContactName,
                       Phone = @Phone,
                       Email = @Email,
                       Address = @Address,
                       Province = @Province
                   WHERE SupplierID = @SupplierID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int rows = await connection.ExecuteAsync(
                @"DELETE FROM Suppliers WHERE SupplierID=@id",
                new { id });

            return rows > 0;
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int count = await connection.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*) FROM Products WHERE SupplierID=@id",
                new { id });

            return count > 0;
        }
        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int count = await connection.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*)
                  FROM Suppliers
                  WHERE Email = @email
                  AND SupplierID <> @id",
                new { email, id });

            return count == 0;
        }

        public Task<bool> IsUsed(int id)
        {
            throw new NotImplementedException();
        }
    }
}