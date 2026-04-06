        using Dapper;
        using SV22T1020382.DataLayers.Interfaces;
        using SV22T1020382.DataLayers.SQLServer;
        using SV22T1020382.Models.Common;
        using SV22T1020382.Models.Partner;

        public class CustomerRepository : BaseRepository, ICustomerRepository
        {
            public CustomerRepository(string connectionString) : base(connectionString)
            {
            }

            public async Task<PagedResult<Customer>> ListAsync(PaginationSearchInput input)
            {
                var result = new PagedResult<Customer>()
                {
                    Page = input.Page,
                    PageSize = input.PageSize
                };

                using var connection = GetConnection();
                await connection.OpenAsync();

                string searchValue = $"%{input.SearchValue}%";

                result.RowCount = await connection.ExecuteScalarAsync<int>(
                    @"SELECT COUNT(*) FROM Customers
                      WHERE CustomerName LIKE @searchValue",
                    new { searchValue });

                result.DataItems = (await connection.QueryAsync<Customer>(
                    @"SELECT *
                      FROM Customers
                      WHERE CustomerName LIKE @searchValue
                      ORDER BY CustomerName
                      OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY",
                    new
                    {
                        searchValue,
                        offset = input.Offset,
                        pageSize = input.PageSize
                    })).ToList();

                return result;
            }

            public async Task<Customer?> GetAsync(int id)
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                return await connection.QueryFirstOrDefaultAsync<Customer>(
                    "SELECT * FROM Customers WHERE CustomerID=@id",
                    new { id });
            }

            public async Task<int> AddAsync(Customer data)
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                return Convert.ToInt32(await connection.ExecuteScalarAsync(
                        @"INSERT INTO Customers(CustomerName,ContactName,Phone,Email,Address,Province)
                          VALUES(@CustomerName,@ContactName,@Phone,@Email,@Address,@Province);
                          SELECT SCOPE_IDENTITY();",
                        data));
            }

            public async Task<bool> UpdateAsync(Customer data)
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                int rows = await connection.ExecuteAsync(
                        @"UPDATE Customers
                          SET CustomerName=@CustomerName,
                              ContactName=@ContactName,
                              Phone=@Phone,
                              Email=@Email,
                              Address=@Address,
                              Province=@Province
                          WHERE CustomerID=@CustomerID",
                        data);

                return rows > 0;
            }

            public async Task<bool> DeleteAsync(int id)
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                int rows = await connection.ExecuteAsync(
                    "DELETE FROM Customers WHERE CustomerID=@id",
                    new { id });

                return rows > 0;
            }

            public async Task<bool> IsUsedAsync(int id)
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                int count = await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM Orders WHERE CustomerID=@id",
                    new { id });

                return count > 0;
            }

            public async Task<bool> ValidateEmailAsync(string email, int id = 0)
            {
                using var connection = GetConnection();
                await connection.OpenAsync();

                int count = await connection.ExecuteScalarAsync<int>(
                    @"SELECT COUNT(*) FROM Customers
                      WHERE Email=@email AND CustomerID<>@id",
                    new { email, id });

                return count == 0;
            }

            public Task<bool> IsUsed(int id)
            {
                throw new NotImplementedException();
            }
            // LOGIN
            public async Task<Customer?> GetByEmailAsync(string email)
            {
                using var conn = GetConnection();
                await conn.OpenAsync();

                return await conn.QueryFirstOrDefaultAsync<Customer>(
                    @"SELECT * FROM Customers 
                      WHERE Email=@email",
                    new { email });
            }

            // REGISTER
            public async Task<int> AddAsync1(Customer c)
            {
                using var conn = GetConnection();
                await conn.OpenAsync();

                return Convert.ToInt32(await conn.ExecuteScalarAsync(
                    @"INSERT INTO Customers(CustomerName, ContactName, Email, Password)
                      VALUES(@CustomerName, @ContactName, @Email, @Password);
                      SELECT SCOPE_IDENTITY();", c));
            }

            // CHECK EMAIL
            public async Task<bool> EmailExists(string email)
            {
                using var conn = GetConnection();
                await conn.OpenAsync();

                int count = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM Customers WHERE Email=@email",
                    new { email });

                return count > 0;
            }

            // UPDATE PASSWORD
            public async Task<bool> UpdatePassword(int id, string pass)
            {
                using var conn = GetConnection();
                await conn.OpenAsync();

                int rows = await conn.ExecuteAsync(
                    "UPDATE Customers SET Password=@pass WHERE CustomerID=@id",
                    new { pass, id });

                return rows > 0;
            }
    public async Task<bool> UpdateProfile(Customer customer)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();
        int rows = await conn.ExecuteAsync(@"
            UPDATE Customers
            SET CustomerName = @CustomerName,
                ContactName = @ContactName,
                Phone = @Phone,
                Address = @Address
            WHERE CustomerID = @CustomerID
        ", customer);
        return rows > 0;
    }
}