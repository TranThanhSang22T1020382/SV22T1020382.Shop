using Microsoft.AspNetCore.Mvc;
using SV22T1020382.BusinessLayers;
using SV22T1020382.Models.Common;
using SV22T1020382.Models.HR;
using System.ComponentModel.DataAnnotations;

namespace SV22T1020382.Shop.Controllers
{
    public class EmployeeController : Controller
    {
        public const string SEARCH_EMPLOYEE = "SearchEmployee";
        public const int PAGE_SIZE = 10;
        /// <summary>
        /// tìm kiếm, phân trang, sắp xếp nhân viên
        /// </summary>
        public async Task<IActionResult> Index(PaginationSearchInput? input, int? highlightId)
        {
            // Nếu không có input → lấy từ Session
            if (input == null || input.Page <= 0)
            {
                input = ApplicationContext.GetSessionData<PaginationSearchInput>(SEARCH_EMPLOYEE)
                        ?? new PaginationSearchInput()
                        {
                            Page = 1,
                            PageSize = PAGE_SIZE,
                            SearchValue = ""
                        };
            }

            // Đảm bảo hợp lệ
            if (input.PageSize <= 0)
                input.PageSize = PAGE_SIZE;

            // Lưu lại session
            ApplicationContext.SetSessionData(SEARCH_EMPLOYEE, input);

            var data = await HRDataService.ListEmployeesAsync(input);
            if (highlightId.HasValue)
            {
                input.Page = 1;
                data.DataItems = data.DataItems
                    .Where(x => x.EmployeeID == highlightId.Value)
                    .ToList();

                data.RowCount = data.DataItems.Count;
            }
            ViewBag.HighlightId = highlightId;
            ViewBag.SearchValue = input.SearchValue;

            return View(data);
        }

        /// <summary>
        /// thêm mới nhân viên
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhân viên";
            var model = new Employee()
            {
                EmployeeID = 0,
                IsWorking = true
            };
            return View("Edit", model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin nhân viên";
            var model = await HRDataService.GetEmployeeAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveData(Employee data, IFormFile? uploadPhoto)
        {
            try
            {
                ViewBag.Title = data.EmployeeID == 0 ? "Bổ sung nhân viên" : "Cập nhật thông tin nhân viên";

                if (string.IsNullOrWhiteSpace(data.FullName))
                    ModelState.AddModelError(nameof(data.FullName), "Vui lòng nhập họ tên nhân viên");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Vui lòng nhập email nhân viên");
                else if (!new EmailAddressAttribute().IsValid(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Email không hợp lệ");
                else if (!await HRDataService.ValidateEmployeeEmailAsync(data.Email, data.EmployeeID))
                    ModelState.AddModelError(nameof(data.Email), "Email đã được sử dụng bởi nhân viên khác");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                // Upload ảnh
                if (uploadPhoto != null)
                {
                    var folder = Path.Combine(ApplicationContext.WWWRootPath, "images/employees");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(uploadPhoto.FileName)}";
                    var filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await uploadPhoto.CopyToAsync(stream);
                    }

                    data.Photo = fileName;
                }

                // xử lý null
                data.Address ??= "";
                data.Phone ??= "";
                data.Photo ??= "nophoto.png";

                int id;
                if (data.EmployeeID == 0)
                {
                    id = await HRDataService.AddEmployeeAsync(data);
                }
                else
                {
                    await HRDataService.UpdateEmployeeAsync(data);
                    id = data.EmployeeID;
                }

                return RedirectToAction("Index", new { highlightId = id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hệ thống đang bận. Vui lòng thử lại.");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// xóa nhân viên
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            var data = await HRDataService.GetEmployeeAsync(id);

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Employee data)
        {
            await HRDataService.DeleteEmployeeAsync(data.EmployeeID);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// đổi mật khẩu nhân viên
        /// </summary>
        public IActionResult ChangePassword(int id)
        {
            return View();
        }

        /// <summary>
        /// thay đổi quyền của nhân viên
        /// </summary>
        public IActionResult ChangeRole(int id)
        {
            return View();
        }
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            //tìm kiếm
            var result = await HRDataService.ListEmployeesAsync(input);
            //lưu lại điều kiện tìm kiếm vào Session để lần sau vào trang Index sẽ tự động tìm kiếm
            ApplicationContext.SetSessionData(SEARCH_EMPLOYEE, input);
            ViewBag.SearchValue = input.SearchValue;
            //trả về kết quả cho View
            return View(result);
        }
    }
}
