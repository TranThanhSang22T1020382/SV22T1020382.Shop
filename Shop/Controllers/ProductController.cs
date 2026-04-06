using Microsoft.AspNetCore.Mvc;
using SV22T1020382.BusinessLayers;
using SV22T1020382.Models.Catalog;

namespace SV22T1020382.Web.Controllers
{
    [AuthorizeUser]
    public class ProductController : Controller
    {
        public const int PAGE_SIZE = 12;

        public IActionResult Index()
        {
            
            return View();
        }

        public async Task<IActionResult> Detail(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);

            if (product == null)
                return RedirectToAction("Index", "Home");

            var photos = await CatalogDataService.ListPhotosAsync(id);
            var attributes = await CatalogDataService.ListAttributesAsync(id);

            ViewBag.Photos = photos;
            ViewBag.Attributes = attributes;

            return View(product);
        }
    }
}