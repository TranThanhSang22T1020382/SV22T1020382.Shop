using Microsoft.AspNetCore.Mvc;
using SV22T1020382.BusinessLayers;
using SV22T1020382.Models.Catalog;
using SV22T1020382.Models.Common;
using SV22T1020382.Shop.Models;
using System.Diagnostics;

namespace SV22T1020382.Shop.Controllers
{
    public class HomeController : Controller
    {
        public const int PAGE_SIZE = 9;
        public const string SEARCH_PRODUCT = "SearchProduct";
        public async Task<IActionResult> Index(ProductSearchInput? input, int? highlightId)
        {
            input.PageSize = PAGE_SIZE;
            if (input == null || input.Page <= 0)
            {
                input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT)
                        ?? new ProductSearchInput()
                        {
                            Page = 1,
                            PageSize = PAGE_SIZE,
                            SearchValue = ""
                        };
            }

            if (input.PageSize <= 0)
                input.PageSize = PAGE_SIZE;

            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            var data = await CatalogDataService.ListProductsAsync(input);
            if (highlightId.HasValue)
            {
                input.Page = 1;
                data.DataItems = data.DataItems
                    .Where(x => x.ProductID == highlightId.Value)
                    .ToList();

                data.RowCount = data.DataItems.Count;
            }
            ViewBag.Categories = await CatalogDataService.ListCategoriesAsync();
            ViewBag.MinPrice = input.MinPrice;
            ViewBag.MaxPrice = input.MaxPrice;
            ViewBag.CategoryID = input.CategoryID;
            ViewBag.HighlightId = highlightId;
            ViewBag.SearchValue = input.SearchValue;
            return View(data);
        }
        

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
