using Microsoft.AspNetCore.Mvc;
using SV22T1020382.Models.Partner;

namespace SV22T1020382.Shop.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await CustomerDataService.Login(email, password);

            if (user == null)
            {
                ViewBag.Error = "Sai email hoặc mật khẩu";
                return View();
            }

            HttpContext.Session.SetInt32("USER_ID", user.CustomerID);
            HttpContext.Session.SetString("USER_NAME", user.CustomerName);

            return RedirectToAction("Index", "Home");
        }

        // REGISTER
        [HttpPost]
        public async Task<IActionResult> Register(string name, string email, string password)
        {
            var msg = await CustomerDataService.Register(new Customer
            {
                CustomerName = name,
                Email = email,
                Password = password
            });

            if (!string.IsNullOrEmpty(msg))
            {
                TempData["Error"] = msg;
            }

            return RedirectToAction("Login");
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // PROFILE
        public IActionResult Profile()
        {
            return View();
        }

        // CHANGE PASSWORD
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string newPass)
        {
            int? id = HttpContext.Session.GetInt32("USER_ID");

            if (id != null)
            {
                await CustomerDataService.ChangePassword(id.Value, newPass);
            }

            return RedirectToAction("Profile");
        }
    }
}
