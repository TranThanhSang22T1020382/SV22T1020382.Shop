using Microsoft.AspNetCore.Mvc;
using SV22T1020382.BusinessLayers;
using SV22T1020382.Models.Sales;

namespace SV22T1020382.Shop.Controllers
{
    [AuthorizeUser]
    public class HistoryController : Controller
    {
        public async Task<IActionResult> History(int page = 1)
        {
            int? customerId = HttpContext.Session.GetInt32("USER_ID");

            if (customerId == null)
                return new RedirectToActionResult("Login", "Customer", null);

            var input = new OrderSearchInput()
            {
                Page = page,
                PageSize = 10,
                CustomerID = customerId.Value
            };

            var result = await SalesDataService.ListOrdersAsync(input);

            return View(result);
        }
    }
}
