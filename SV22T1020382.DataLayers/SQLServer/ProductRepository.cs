using Dapper;
using SV22T1020382.DataLayers.Interfaces;
using SV22T1020382.Models.Catalog;
using SV22T1020382.Models.Common;

namespace SV22T1020382.DataLayers.SQLServer
{
    public class ProductRepository : BaseRepository, IProductRepository
    {
        public ProductRepository(string connectionString) : base(connectionString)
        {
        }

        public async Task<PagedResult<Product>> ListAsync(ProductSearchInput input)
        {
            var result = new PagedResult<Product>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using var connection = GetConnection();
            await connection.OpenAsync();

            string searchValue = $"%{input.SearchValue}%";

            string where = @"WHERE ProductName LIKE @searchValue";

            if (input.CategoryID > 0)
                where += " AND CategoryID = @CategoryID";

            result.RowCount = await connection.ExecuteScalarAsync<int>(
            @"SELECT COUNT(*) 
              FROM Products
              WHERE ProductName LIKE @searchValue
              AND (@categoryID = 0 OR CategoryID = @categoryID)
              AND (@minPrice = 0 OR Price >= @minPrice)
              AND (@maxPrice = 0 OR Price <= @maxPrice)",
            new
            {
            searchValue,
            categoryID = input.CategoryID,
            minPrice = input.MinPrice,
            maxPrice = input.MaxPrice
            });

            result.DataItems = (await connection.QueryAsync<Product>(
                @"SELECT 
                    p.*,
                    c.CategoryName AS CategoryName,
                    s.SupplierName AS SupplierName
                  FROM Products p
                  JOIN Categories c ON p.CategoryID = c.CategoryID
                  JOIN Suppliers s ON p.SupplierID = s.SupplierID
                  WHERE p.ProductName LIKE @searchValue
                  AND (@categoryID = 0 OR p.CategoryID = @categoryID)
                  AND (@minPrice = 0 OR p.Price >= @minPrice)
                  AND (@maxPrice = 0 OR p.Price <= @maxPrice)
                  ORDER BY p.ProductName
                  OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY",
            new
            {
                searchValue,
                categoryID = input.CategoryID,
                minPrice = input.MinPrice,
                maxPrice = input.MaxPrice,
                offset = input.Offset,
                pageSize = input.PageSize
            })).ToList();

            return result;
        }

        public async Task<Product?> GetAsync(int id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<Product>(
                @"SELECT 
                    p.*,
                    c.CategoryName AS CategoryName,
                    s.SupplierName AS SupplierName
                  FROM Products p
                  JOIN Categories c ON p.CategoryID = c.CategoryID
                  JOIN Suppliers s ON p.SupplierID = s.SupplierID
                  WHERE p.ProductID = @id",
                new { id });
        }

        public async Task<int> AddAsync(Product data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return Convert.ToInt32(await connection.ExecuteScalarAsync(
                @"INSERT INTO Products(ProductName, SupplierID, CategoryID, Unit, Price)
                  VALUES(@ProductName,@SupplierID,@CategoryID,@Unit,@Price);
                  SELECT SCOPE_IDENTITY();",
                data));
        }

        public async Task<bool> UpdateAsync(Product data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int rows = await connection.ExecuteAsync(
                @"UPDATE Products
                  SET ProductName=@ProductName,
                      SupplierID=@SupplierID,
                      CategoryID=@CategoryID,
                      Unit=@Unit,
                      Price=@Price
                  WHERE ProductID=@ProductID",
                data);

            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int rows = await connection.ExecuteAsync(
                "DELETE FROM Products WHERE ProductID=@id",
                new { id });

            return rows > 0;
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int count = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM OrderDetails WHERE ProductID=@id",
                new { id });

            return count > 0;
        }

        // ATTRIBUTE
        public async Task<List<ProductAttribute>> ListAttributesAsync(int productID)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            var data = await connection.QueryAsync<ProductAttribute>(
                "SELECT * FROM ProductAttributes WHERE ProductID=@productID",
                new { productID });

            return data.ToList();
        }

        public async Task<ProductAttribute?> GetAttributeAsync(long attributeID)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<ProductAttribute>(
                "SELECT * FROM ProductAttributes WHERE AttributeID=@attributeID",
                new { attributeID });
        }

        public async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return Convert.ToInt64(await connection.ExecuteScalarAsync(
                @"INSERT INTO ProductAttributes(ProductID, AttributeName, AttributeValue)
                  VALUES(@ProductID,@AttributeName,@AttributeValue);
                  SELECT SCOPE_IDENTITY();",
                data));
        }

        public async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int rows = await connection.ExecuteAsync(
                @"UPDATE ProductAttributes
                  SET AttributeName=@AttributeName,
                      AttributeValue=@AttributeValue
                  WHERE AttributeID=@AttributeID",
                data);

            return rows > 0;
        }

        public async Task<bool> DeleteAttributeAsync(long attributeID)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int rows = await connection.ExecuteAsync(
                "DELETE FROM ProductAttributes WHERE AttributeID=@attributeID",
                new { attributeID });

            return rows > 0;
        }

        // PHOTO
        public async Task<List<ProductPhoto>> ListPhotosAsync(int productID)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            var data = await connection.QueryAsync<ProductPhoto>(
                "SELECT * FROM ProductPhotos WHERE ProductID=@productID",
                new { productID });

            return data.ToList();
        }

        public async Task<ProductPhoto?> GetPhotoAsync(long photoID)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<ProductPhoto>(
                "SELECT * FROM ProductPhotos WHERE PhotoID=@photoID",
                new { photoID });
        }

        public async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return Convert.ToInt64(await connection.ExecuteScalarAsync(
                @"INSERT INTO ProductPhotos(ProductID, Photo, Description)
                  VALUES(@ProductID,@Photo,@Description);
                  SELECT SCOPE_IDENTITY();",
                data));
        }

        public async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int rows = await connection.ExecuteAsync(
                @"UPDATE ProductPhotos
                  SET Photo=@Photo,
                      Description=@Description
                  WHERE PhotoID=@PhotoID",
                data);

            return rows > 0;
        }

        public async Task<bool> DeletePhotoAsync(long photoID)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int rows = await connection.ExecuteAsync(
                "DELETE FROM ProductPhotos WHERE PhotoID=@photoID",
                new { photoID });

            return rows > 0;
        }

        public async Task<List<ProductPhoto>> ListPhotoAsync(int productID)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            var data = await connection.QueryAsync<ProductPhoto>(
                "SELECT * FROM ProductPhotos WHERE ProductID=@productID",
                new { productID });

            return data.ToList();
        }
    }
}