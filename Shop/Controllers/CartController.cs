using Microsoft.AspNetCore.Mvc;
using SV22T1020382.Shop;
using SV22T1020382.BusinessLayers;
using SV22T1020382.Models.Sales;

[AuthorizeUser]
public class CartController : Controller
{
    // VIEW CART
    public IActionResult GetCount()
    {
        var cart = ShoppingCartHelper.GetShoppingCart();
        int totalItems = cart.Sum(x => x.Quantity);
        return Json(totalItems);
    }
    public IActionResult Index()
    {
        var cart = ShoppingCartHelper.GetShoppingCart();
        return View(cart);
    }

    // ADD TO CART
    public async Task<IActionResult> Add(int id, string? returnUrl = null)
    {
        int? userId = HttpContext.Session.GetInt32("USER_ID");
        if (userId == null)
        {
            return RedirectToAction("Login", "Customer", new
            {
                returnUrl = returnUrl ?? Url.Action("Index", "Home"),
                productId = id
            });
        }
        var product = await CatalogDataService.GetProductAsync(id);

        if (product != null)
        {
            ShoppingCartHelper.AddItemToCart(new OrderDetailViewInfo
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Photo = product.Photo,
                Quantity = 1,
                SalePrice = product.Price
            });
        }

        var cart = ShoppingCartHelper.GetShoppingCart();
        int totalItems = cart.Sum(x => x.Quantity);

        return Json(new { success = true, count = totalItems });
    }

    // UPDATE
    [HttpPost]
    public IActionResult Update(int productId, int quantity)
    {
        var item = ShoppingCartHelper.GetCartItem(productId);

        if (item != null)
        {
            ShoppingCartHelper.UpdateItemInCart(productId, quantity, item.SalePrice);
        }

        return RedirectToAction("Index");
    }

    // DELETE
    public IActionResult Delete(int id)
    {
        ShoppingCartHelper.RemoveItemFromCart(id);
        return RedirectToAction("Index");
    }

    // CLEAR
    public IActionResult Clear()
    {
        ShoppingCartHelper.ClearCart();
        return RedirectToAction("Index");
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateAjax([FromBody] CartUpdateModel model)
    {
        if (model == null || model.Quantity < 1)
            return BadRequest();

        var item = ShoppingCartHelper.GetCartItem(model.ProductId);
        if (item != null)
            ShoppingCartHelper.UpdateItemInCart(model.ProductId, model.Quantity, item.SalePrice);

        return Ok();
    }

    public class CartUpdateModel
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
    //[HttpPost]
    //public IActionResult UpdateAjax([FromBody] dynamic data)
    //{
    //    int id = (int)data.productId;
    //    int qty = (int)data.quantity;

    //    var item = ShoppingCartHelper.GetCartItem(id);

    //    if (item != null)
    //        ShoppingCartHelper.UpdateItemInCart(id, qty, item.SalePrice);

    //    return Ok();
    //}

    public IActionResult DeleteAjax(int id)
    {
        ShoppingCartHelper.RemoveItemFromCart(id);
        return Ok();
    }
    public async Task<IActionResult> Checkout()
    {
        var cart = ShoppingCartHelper.GetShoppingCart();

        if (cart.Count == 0)
            return RedirectToAction("Index");

        // 👉 lấy CustomerID từ session (nếu chưa login thì tạm = 1)
        //int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 1;
        int customerId = HttpContext.Session.GetInt32("USER_ID") ?? 0;

        if (customerId == 0)
            return RedirectToAction("Login", "Account");
        // 🔥 tạo đơn hàng
        var order = new Order
        {
            CustomerID = customerId,
            DeliveryAddress = "Chưa nhập",
            DeliveryProvince = "Chưa nhập"
        };

        int orderId = await SalesDataService.AddOrderAsync(order);

        // 🔥 lưu chi tiết
        foreach (var item in cart)
        {
            await SalesDataService.AddDetailAsync(new OrderDetail
            {
                OrderID = orderId,
                ProductID = item.ProductID,
                Quantity = item.Quantity,
                SalePrice = item.SalePrice
            });
        }

        // 🔥 clear cart
        ShoppingCartHelper.ClearCart();

        return RedirectToAction("History");
    }

}