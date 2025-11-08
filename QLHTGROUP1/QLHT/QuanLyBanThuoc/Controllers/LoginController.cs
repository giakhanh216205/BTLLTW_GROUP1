using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanThuoc.Data;
using QuanLyBanThuoc.Models;

namespace QuanLyBanThuoc.Controllers
{
    public class LoginController : Controller
    {
        private QuanLyBanThuocContext db;

        public LoginController(QuanLyBanThuocContext context)
        {
            db = context;
        }

        public ActionResult Index(User model)
        {
            HttpContext.Session.Clear();
            if (ModelState.IsValid)
            {
                var user = db.Users
                    .FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);

                if (user != null)
                {
                    HttpContext.Session.SetString("CurrentUsername", user.Username);
                    HttpContext.Session.SetInt32("EmployeeId", user.UserId);

                    if (user.RoleId == 1 || user.Username.Contains("admin"))
                    {
                        return RedirectToAction("Admin", "Menu");
                    }
                    else if (user.RoleId == 2 || user.Username.Contains("employee"))
                    {
                        return RedirectToAction("IndexEmployee", "Supplier");
                    }
                    else if (user.RoleId == 3 || user.Username.Contains("customer"))
                    {
                        return RedirectToAction("IndexCustomer", "Product");
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = "Tên người dùng hoặc mật khẩu không chính xác.";
                }
            }
            return View(model);
        }
    }
}
