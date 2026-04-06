using Dapper;
using Microsoft.AspNetCore.Mvc;
using SV22T1020382.Shop;
using SV22T1020382.Models.Sales;
using SV22T1020382.Shop.AppCodes;
using SV22T1020382.BusinessLayers;

namespace SV22T1020382.Shop.Controllers
{
    [AuthorizeUser]
    public class OrderController : Controller
    {
        // ======================
        // CHECKOUT PAGE
        // ======================
        public IActionResult Checkout()
        {
            var cart = ShoppingCartHelper.GetShoppingCart();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            return View(cart);
        }

        // ======================
        // ĐẶT HÀNG
        // ======================
        [HttpPost]
        public async Task<IActionResult> Checkout(string address, string province)
        {
            int? customerId = HttpContext.Session.GetInt32("USER_ID");

            if (customerId == null)
                return RedirectToAction("Login", "Customer");

            var cart = ShoppingCartHelper.GetShoppingCart();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            using var conn = DapperHelper.GetConnection();
            await conn.OpenAsync();

            using var trans = conn.BeginTransaction();

            try
            {
                // 1. TẠO ORDER
                int orderId = await conn.ExecuteScalarAsync<int>(
                    @"INSERT INTO Orders
                (CustomerID, OrderTime, DeliveryAddress, DeliveryProvince, Status)
                VALUES (@customerId, GETDATE(), @address, @province, 1);
                SELECT SCOPE_IDENTITY();",
                    new { customerId, address, province }, trans);

                // 2. ADD ORDER DETAILS
                foreach (var item in cart)
                {
                    await conn.ExecuteAsync(
                        @"INSERT INTO OrderDetails(OrderID, ProductID, Quantity, SalePrice)
                      VALUES(@OrderID, @ProductID, @Quantity, @SalePrice)",
                        new
                        {
                            OrderID = orderId,
                            item.ProductID,
                            item.Quantity,
                            item.SalePrice
                        }, trans);
                }

                trans.Commit();

                // XÓA GIỎ
                ShoppingCartHelper.ClearCart();

                return RedirectToAction("Success", new { id = orderId });
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        // ======================
        // THÀNH CÔNG
        // ======================
        public IActionResult Success(int id)
        {
            ViewBag.OrderID = id;
            return View();
        }

        // ======================
        // DANH SÁCH ĐƠN
        // ======================
        public async Task<IActionResult> MyOrders()
        {
            int? customerId = HttpContext.Session.GetInt32("USER_ID");

            if (customerId == null)
                return RedirectToAction("Login", "Customer");

            using var conn = DapperHelper.GetConnection();
            await conn.OpenAsync();

            var orders = await conn.QueryAsync(
                @"SELECT * FROM Orders
              WHERE CustomerID=@customerId
              ORDER BY OrderTime DESC",
                new { customerId });

            return View(orders);
        }

        // ======================
        // CHI TIẾT ĐƠN
        // ======================
        public async Task<IActionResult> Details(int id, string? returnUrl = null)
        {
            using var conn = DapperHelper.GetConnection();
            await conn.OpenAsync();

            var details = await conn.QueryAsync<OrderDetailViewInfo>(
                @"SELECT od.*, p.ProductName, p.Photo,
                 o.OrderTime, o.Status
                  FROM OrderDetails od
                  JOIN Products p ON p.ProductID = od.ProductID
                  JOIN Orders o ON o.OrderID = od.OrderID
                  WHERE od.OrderID=@id",
                new { id });

            ViewBag.ReturnUrl = returnUrl;

            return View(details.ToList());
        }

        // ======================
        // HỦY ĐƠN
        // ======================
        public async Task<IActionResult> Cancel(int id)
        {
            using var conn = DapperHelper.GetConnection();
            await conn.OpenAsync();

            await conn.ExecuteAsync(
                @"UPDATE Orders
              SET Status = 4, FinishedTime = GETDATE()
              WHERE OrderID=@id AND Status = 1",
                new { id });

            return RedirectToAction("MyOrders");
        }
    }
}