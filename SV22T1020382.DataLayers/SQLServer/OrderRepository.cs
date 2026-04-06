using Dapper;
using SV22T1020382.DataLayers.Interfaces;
using SV22T1020382.Models.Common;
using SV22T1020382.Models.Sales;

namespace SV22T1020382.DataLayers.SQLServer
{
    public class OrderRepository : BaseRepository, IOrderRepository
    {
        public OrderRepository(string connectionString) : base(connectionString)
        {
        }

        public async Task<int> CountAsync(OrderSearchInput input)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            string searchValue = $"%{input.SearchValue}%";

            int count = await connection.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*)
                  FROM Orders o
                  LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                  WHERE c.CustomerName LIKE @searchValue",
                new { searchValue });

            return count;
        }

        //public async Task<List<Order>> ListAsync(OrderSearchInput input)
        //{
        //    using var connection = GetConnection();
        //    await connection.OpenAsync();

        //    string searchValue = $"%{input.SearchValue}%";

        //    var data = await connection.QueryAsync<Order>(
        //        @"SELECT *
        //          FROM Orders o
        //          LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
        //          WHERE c.CustomerName LIKE @searchValue
        //          ORDER BY o.OrderTime DESC
        //          OFFSET @offset ROWS
        //          FETCH NEXT @pageSize ROWS ONLY",
        //        new
        //        {
        //            searchValue,
        //            offset = input.Offset,
        //            pageSize = input.PageSize
        //        });

        //    return data.ToList();
        //}

        public async Task<Order?> GetAsync(int orderID)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<Order>(
                @"SELECT *
                  FROM Orders
                  WHERE OrderID=@orderID",
                new { orderID });
        }

        public async Task<int> AddAsync(Order data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            return Convert.ToInt32(await connection.ExecuteScalarAsync(
                @"INSERT INTO Orders
                    (CustomerID,EmployeeID,OrderTime,DeliveryProvince,DeliveryAddress)
                  VALUES
                    (@CustomerID,@EmployeeID,@OrderTime,@DeliveryProvince,@DeliveryAddress);
                  SELECT SCOPE_IDENTITY();",
                data));
        }

        public async Task<bool> UpdateAsync(Order data)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int rows = await connection.ExecuteAsync(
                @"UPDATE Orders
                  SET CustomerID=@CustomerID,
                      EmployeeID=@EmployeeID,
                      DeliveryProvince=@DeliveryProvince,
                      DeliveryAddress=@DeliveryAddress
                  WHERE OrderID=@OrderID",
                data);

            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int orderID)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int rows = await connection.ExecuteAsync(
                @"DELETE FROM Orders
                  WHERE OrderID=@orderID",
                new { orderID });

            return rows > 0;
        }

        public async Task<bool> IsUsedAsync(int orderID)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            int count = await connection.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*)
                  FROM OrderDetails
                  WHERE OrderID=@orderID",
                new { orderID });

            return count > 0;
        }

        async Task<PagedResult<OrderSearchInfo>> IOrderRepository.ListAsync(OrderSearchInput input)
        {
            var result = new PagedResult<OrderSearchInfo>();

            using var connection = GetConnection();
            await connection.OpenAsync();

            string searchValue = $"%{input.SearchValue}%";

            // 1. Đếm số lượng
            result.RowCount = await connection.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*)
          FROM Orders o
          LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
          WHERE o.CustomerID = @CustomerID
            AND (@Status = 0 OR o.Status = @Status)
            AND (@DateFrom IS NULL OR o.OrderTime >= @DateFrom)
            AND (@DateTo IS NULL OR o.OrderTime <= @DateTo)",
                new
                {
                    input.CustomerID,
                    Status = (int)input.Status,
                    input.DateFrom,
                    input.DateTo
                });

            // 2. Lấy dữ liệu + join + tính tổng tiền
            var data = await connection.QueryAsync<OrderSearchInfo>(
                @"SELECT 
                o.*,
                c.CustomerName,
                c.Phone AS CustomerPhone,
                e.FullName AS EmployeeName,
                ISNULL(SUM(od.Quantity * od.SalePrice),0) AS SumOfPrice
          FROM Orders o
          LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
          LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
          LEFT JOIN OrderDetails od ON o.OrderID = od.OrderID
          WHERE o.CustomerID = @CustomerID
            AND (@Status = 0 OR o.Status = @Status)
            AND (@DateFrom IS NULL OR o.OrderTime >= @DateFrom)
            AND (@DateTo IS NULL OR o.OrderTime <= @DateTo)
          GROUP BY 
                o.OrderID, o.CustomerID, o.OrderTime,
                o.DeliveryProvince, o.DeliveryAddress,
                o.EmployeeID, o.AcceptTime,
                o.ShipperID, o.ShippedTime,
                o.FinishedTime, o.Status,
                c.CustomerName, c.Phone,
                e.FullName
          ORDER BY o.OrderTime DESC
          OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY",
                new
                {
                    input.CustomerID,
                    Status = (int)input.Status,
                    input.DateFrom,
                    input.DateTo,
                    input.Offset,
                    input.PageSize
                });

            result.DataItems = data.ToList();
            result.Page = input.Page;
            result.PageSize = input.PageSize;

            return result;
        }

        Task<OrderViewInfo?> IOrderRepository.GetAsync(int orderID)
        {
            throw new NotImplementedException();
        }

        public Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            throw new NotImplementedException();
        }

        public Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            throw new NotImplementedException();
        }

        public Task<bool> AddDetailAsync(OrderDetail data)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            throw new NotImplementedException();
        }
    }
}