using Dapper;
using SV22T1020382.DataLayers.Interfaces;
using SV22T1020382.Models.Catalog;
using SV22T1020382.Models.Common;

namespace SV22T1020382.DataLayers.SQLServer
{
    /// <summary>
    /// Cài đặt các phép xử lý dữ liệu liên quan đến loại hàng
    /// </summary>
    public class CategoryRepository : BaseRepository, IGenericRepository<Category>
    {
        public CategoryRepository(string connectionString) : base(connectionString)
        {
        }

        /// <summary>
        /// Tìm kiếm và phân trang danh sách loại hàng
        /// </summary>
        public async Task<PagedResult<Category>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Category>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string searchValue = $"%{input.SearchValue}%";

                // Đếm tổng số dòng
                string countSql = @"SELECT COUNT(*) 
                                    FROM Categories
                                    WHERE CategoryName LIKE @searchValue";

                result.RowCount = await connection.ExecuteScalarAsync<int>(
                    countSql,
                    new { searchValue }
                );

                // Lấy dữ liệu phân trang
                string dataSql = @"
                    SELECT *
                    FROM Categories
                    WHERE CategoryName LIKE @searchValue
                    ORDER BY CategoryName
                    OFFSET @offset ROWS
                    FETCH NEXT @pageSize ROWS ONLY";

                result.DataItems = (await connection.QueryAsync<Category>(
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

        /// <summary>
        /// Lấy thông tin một loại hàng
        /// </summary>
        public async Task<Category?> GetAsync(int id)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string sql = @"SELECT * 
                               FROM Categories
                               WHERE CategoryID = @id";

                return await connection.QueryFirstOrDefaultAsync<Category>(
                    sql,
                    new { id }
                );
            }
        }

        /// <summary>
        /// Thêm loại hàng mới
        /// </summary>
        public async Task<int> AddAsync(Category data)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string sql = @"
                    INSERT INTO Categories(CategoryName, Description)
                    VALUES(@CategoryName, @Description);
                    SELECT SCOPE_IDENTITY();";

                return Convert.ToInt32(await connection.ExecuteScalarAsync(
                    sql,
                    data
                ));
            }
        }

        /// <summary>
        /// Cập nhật loại hàng
        /// </summary>
        public async Task<bool> UpdateAsync(Category data)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string sql = @"
                    UPDATE Categories
                    SET CategoryName = @CategoryName,
                        Description = @Description
                    WHERE CategoryID = @CategoryID";

                int rows = await connection.ExecuteAsync(sql, data);
                return rows > 0;
            }
        }

        /// <summary>
        /// Xóa loại hàng
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string sql = @"DELETE FROM Categories
                               WHERE CategoryID = @id";

                int rows = await connection.ExecuteAsync(sql, new { id });
                return rows > 0;
            }
        }

        /// <summary>
        /// Kiểm tra loại hàng có dữ liệu liên quan hay không
        /// </summary>
        public async Task<bool> IsUsedAsync(int id)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();

                string sql = @"SELECT COUNT(*)
                               FROM Products
                               WHERE CategoryID = @id";

                int count = await connection.ExecuteScalarAsync<int>(
                    sql,
                    new { id }
                );

                return count > 0;
            }
        }

        public Task<bool> IsUsed(int id)
        {
            throw new NotImplementedException();
        }
    }
}