using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuanLyBanThuoc.Data;
using QuanLyBanThuoc.Models;
using System.Collections.Immutable;
using System.Security.Claims;
using System.Security.Cryptography;

namespace QuanLyBanThuoc.Controllers
{
    public class OrderController : Controller
    {
        private QuanLyBanThuocContext db;
        public OrderController(QuanLyBanThuocContext context)
        {
            db = context;
        }
        public ActionResult Index(string mid, string searchUsername, DateOnly? startDate, DateOnly? endDate, int page = 1, int pageSize = 10)
        {
            const int pageSize_ = 10;
            if (pageSize <= 0) pageSize = pageSize_;

            var orders = db.Orders
                .Include(o => o.User) 
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails) 
                .ToList();
            if (!string.IsNullOrEmpty(mid))
            {
                orders = orders.Where(l => l.Status == mid).ToList();
            }
            if (!string.IsNullOrEmpty(searchUsername))
            {
                orders = orders.Where(o => o.User != null && o.User.Username.Contains(searchUsername)).ToList();
            }

            if(startDate != null)
            {
                orders = orders.Where(o => o.OrderDate >= startDate.Value).ToList();
            }
            if (endDate != null)
            {
                orders = orders.Where(o => o.OrderDate <= endDate.Value).ToList();
            }

            // Pagination
            int totalRecords = orders.Count;
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            
            var pagedOrders = orders.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchUsername = searchUsername;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.StatusFilter = mid;

            return View(pagedOrders);
        }



        public ActionResult OrdersByStatus(string mid)

        {
        
            var orders = db.Orders.Where(l => l.Status ==mid).ToList();
            return PartialView("OrderTable", orders);
        }
        public IActionResult OrdersByStatusEmployee(string mid)
        {
            var orders = db.Orders.Where(l => l.Status == mid).ToList();
            return PartialView("OrderTableEmployee", orders);
        }


        public ActionResult IndexEmployee(string mid, string searchUsername, DateOnly? startDate, DateOnly? endDate, int page = 1, int pageSize = 10)
        {
            const int pageSize_ = 10;
            if (pageSize <= 0) pageSize = pageSize_;

            var orders = db.Orders
                .Include(o => o.User)
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                .ToList();
            if (!string.IsNullOrEmpty(mid))
            {
                orders = orders.Where(l => l.Status == mid).ToList();
            }
            if (!string.IsNullOrEmpty(searchUsername))
            {
                orders = orders.Where(o => o.User != null && o.User.Username.Contains(searchUsername)).ToList();
            }

            if(startDate != null)
            {
                orders = orders.Where(o => o.OrderDate >= startDate.Value).ToList();
            }
            if (endDate != null)
            {
                orders = orders.Where(o => o.OrderDate <= endDate.Value).ToList();
            }

            // Pagination
            int totalRecords = orders.Count;
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            
            var pagedOrders = orders.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchUsername = searchUsername;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.StatusFilter = mid;

            return View(pagedOrders);
        }
        public ActionResult IndexCustomer()
        {
            var currentUsername = HttpContext.Session.GetString("CurrentUsername");
            if (string.IsNullOrEmpty(currentUsername))
            {
                return RedirectToAction("Index", "Login");
            }

            var orders = db.Orders
            .Include(o => o.User)
            .Where(o => o.User != null && o.User.Username == currentUsername)
            .ToList();


            return View(orders);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = db.Orders
                .Include(o => o.User) 
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            // Kiểm tra quyền Admin
            var userRole = HttpContext.Session.GetString("CurrentRole");
            if (userRole != "Admin")
            {
                TempData["ErrorMessage"] = "Chỉ Admin mới có quyền xóa hóa đơn.";
                return RedirectToAction("Index");
            }

            var order = db.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderId == id);

            if (order != null)
            {

                foreach (var detail in order.OrderDetails.ToList())
                {
                    db.OrderDetails.Remove(detail);
                }


                db.Orders.Remove(order);
                db.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
        public IActionResult DeleteEmployee(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = db.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
        [HttpPost, ActionName("DeleteEmployee")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteEmployeeConfirmed(int id)
        {
            var order = db.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderId == id);

            if (order != null)
            {

                foreach (var detail in order.OrderDetails.ToList())
                {
                    db.OrderDetails.Remove(detail);
                }


                db.Orders.Remove(order);
                db.SaveChanges();
            }

            return RedirectToAction(nameof(IndexEmployee));
        }
        public IActionResult DeleteCustomer(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = db.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
        [HttpPost, ActionName("DeleteCustomer")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCustomerConfirmed(int id)
        {
            var order = db.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderId == id);

            if (order != null)
            {

                foreach (var detail in order.OrderDetails.ToList())
                {
                    db.OrderDetails.Remove(detail);
                }


                db.Orders.Remove(order);
                db.SaveChanges();
            }

            return RedirectToAction(nameof(IndexCustomer));
        }

        public IActionResult Detail(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

           
            var order = db.Orders
                .Include(o => o.User)
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order); 
        }
        public IActionResult DetailEmployee(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var order = db.Orders
                .Include(o => o.User)
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
       
        public IActionResult DetailCustomer(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var order = db.Orders
                .Include(o => o.User)
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmOrder(int orderId)
        {
            var order = db.Orders
                .Include(o => o.OrderDetails) 
                .ThenInclude(od => od.Product) 
                .FirstOrDefault(o => o.OrderId == orderId);

            if (order != null && order.Status == "Chờ xử lý")
            {
          
                decimal totalAmount = 0;

               
                foreach (var detail in order.OrderDetails)
                {
                    totalAmount += detail.Price * detail.Quantity; 
                }

             
                order.TotalAmount = totalAmount;

             
                order.Status = "Hoàn thành";

           
                foreach (var detail in order.OrderDetails)
                {
               
                    var product = db.Products.FirstOrDefault(p => p.ProductId == detail.ProductId);
                    if (product != null && product.Quantity >= detail.Quantity) 
                    {
                        product.Quantity -= detail.Quantity; 
                    }
                    else
                    {
                        
                        ModelState.AddModelError("", $"Không đủ hàng tồn kho cho sản phẩm {product?.ProductName}");
                        return View("Error"); 
                    }
                }

                db.SaveChanges(); 
            }

            return RedirectToAction(nameof(IndexEmployee)); 
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminConfirmOrder(int orderId)
        {
            var order = db.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefault(o => o.OrderId == orderId);

            if (order != null && order.Status == "Chờ xử lý")
            {

                decimal totalAmount = 0;


                foreach (var detail in order.OrderDetails)
                {
                    totalAmount += detail.Price * detail.Quantity;
                }


                order.TotalAmount = totalAmount;


                order.Status = "Hoàn thành";


                foreach (var detail in order.OrderDetails)
                {

                    var product = db.Products.FirstOrDefault(p => p.ProductId == detail.ProductId);
                    if (product != null && product.Quantity >= detail.Quantity)
                    {
                        product.Quantity -= detail.Quantity;
                    }
                    else
                    {

                        ModelState.AddModelError("", $"Không đủ hàng tồn kho cho sản phẩm {product?.ProductName}");
                        return View("Error");
                    }
                }

                db.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }







    }
}

