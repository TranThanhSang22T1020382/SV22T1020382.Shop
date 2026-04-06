using Microsoft.AspNetCore.Mvc;
using SV22T1020382.Models.Partner;

namespace SV22T1020382.Shop.Controllers
{
    public class AccountController : Controller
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
            HttpContext.Session.SetString("USER_CONTACTNAME", user.ContactName);
            HttpContext.Session.SetString("USER_EMAIL", user.Email);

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
            else
            {
                TempData["Success"] = "Đăng ký tài khoản thành công!";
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
        public async Task<IActionResult> ChangePassword(string newPass, string confirmPass)
        {
            int? id = HttpContext.Session.GetInt32("USER_ID");

            if (id == null)
                return RedirectToAction("Login");

            if (string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                TempData["Msg"] = "Vui lòng nhập đầy đủ mật khẩu!";
                return RedirectToAction("Profile");
            }

            if (newPass != confirmPass)
            {
                TempData["Msg"] = "Mật khẩu xác nhận không khớp!";
                return RedirectToAction("Profile");
            }

            await CustomerDataService.ChangePassword(id.Value, newPass);
            TempData["Msg"] = "Đổi mật khẩu thành công!";

            return RedirectToAction("Profile");
        }
        //UPDATE PROFILE
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(Customer model)
        {
            int? id = HttpContext.Session.GetInt32("USER_ID");

            if (id == null)
                return RedirectToAction("Login");

            if (string.IsNullOrEmpty(model.CustomerName))
            {
                TempData["Msg"] = "Tên khách hàng không được để trống!";
                return RedirectToAction("Profile");
            }

            model.CustomerID = id.Value;

            await CustomerDataService.UpdateProfile(model);

            // cập nhật lại session
            HttpContext.Session.SetString("USER_NAME", model.CustomerName ?? "");
            HttpContext.Session.SetString("USER_CONTACTNAME", model.ContactName ?? "");
            HttpContext.Session.SetString("USER_PHONE", model.Phone ?? "");
            HttpContext.Session.SetString("USER_ADDRESS", model.Address ?? "");

            TempData["Msg"] = "Cập nhật thông tin thành công!";

            return RedirectToAction("Profile");
        }
    }
}