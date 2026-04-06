using Dapper;
using SV22T1020382.DataLayers.Interfaces;
using SV22T1020382.Models.Common;
using SV22T1020382.Models.Partner;

namespace SV22T1020382.DataLayers.SQLServer
{
    public class ShipperRepository : BaseRepository, IGenericRepository<Shipper>
    {
        public ShipperRepository(string connectionString) : base(connectionString)
        {
        }

        // ================= LIST =================
        public async Task<PagedResult<Shipper>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Shipper>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using var connection = GetConnection();
            await connection.OpenAsync();

            string searchValue = $"%{input.SearchValue}%";

            result.RowCount = await connection.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*)
                  FROM Shippers
                  WHERE ShipperName LIKE @searchValue",
                new { searchValue });

            result.DataItems = (await connection.QueryAsync<Shipper>(
                @"SELECT *
                  FROM Shippers
                  WHERE ShipperName LIKE @searchValue
                  ORDER BY ShipperName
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

        // ================= GET =================
        public async Task<Shipper?> GetAsync(int id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<Shipper>(
                @"SELECT *
                  FROM Shippers
                  WHERE ShipperID = @id",
                new { id });
        }

        // ================= ADD =================
        public async Task<int> AddAsync(Shipper data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return Convert.ToInt32(await connection.ExecuteScalarAsync(
                @"INSERT INTO Shippers(ShipperName, Phone)
                  VALUES(@ShipperName, @Phone);
                  SELECT SCOPE_IDENTITY();",
                data));
        }

        // ================= UPDATE =================
        public async Task<bool> UpdateAsync(Shipper data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int rows = await connection.ExecuteAsync(
                @"UPDATE Shippers
                  SET ShipperName = @ShipperName,
                      Phone = @Phone
                  WHERE ShipperID = @ShipperID",
                data);

            return rows > 0;
        }

        // ================= DELETE =================
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int rows = await connection.ExecuteAsync(
                @"DELETE FROM Shippers
                  WHERE ShipperID = @id",
                new { id });

            return rows > 0;
        }

        // ================= CHECK USED =================
        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int count = await connection.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*)
                  FROM Orders
                  WHERE ShipperID = @id",
                new { id });

            return count > 0;
        }

        public Task<bool> IsUsed(int id)
        {
            throw new NotImplementedException();
        }
    }
}