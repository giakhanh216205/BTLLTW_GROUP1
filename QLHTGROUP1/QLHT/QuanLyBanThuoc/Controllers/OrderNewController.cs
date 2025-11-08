using Microsoft.AspNetCore.Mvc;
using QuanLyBanThuoc.Models;
using QuanLyBanThuoc.Services;
using System.Globalization;

namespace QuanLyBanThuoc.Controllers
{
    public class OrderNewController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderNewController> _logger;

        public OrderNewController(IOrderService orderService, ILogger<OrderNewController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        /// <summary>
        /// Tạo đơn hàng cho khách hàng cụ thể
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> CreateWithCustomer(int customerId)
        {
            try
            {
                var customer = await _orderService.GetCustomerByIdAsync(customerId);
                if (customer == null)
                {
                    TempData["Error"] = "Khách hàng không tồn tại.";
                    return RedirectToAction("Index", "Customer");
                }

                var model = new CreateOrderViewModel
                {
                    CustomerId = customerId,
                    CustomerName = customer.CustomerName,
                    Address = customer.Address,
                    Phone = customer.Phone,
                    Email = customer.Email,
                    OrderItems = new List<OrderItemViewModel>
                    {
                        new OrderItemViewModel() // Thêm 1 hàng trống
                    }
                };

                ViewBag.Products = await _orderService.GetAllProductsAsync();
                ViewBag.Customers = await _orderService.GetAllCustomersAsync();

                return View("Create", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo đơn hàng cho khách hàng");
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("Index", "Customer");
            }
        }

        /// <summary>
        /// Hiển thị trang tạo đơn hàng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                var model = new CreateOrderViewModel
                {
                    OrderItems = new List<OrderItemViewModel>
                    {
                        new OrderItemViewModel() // Thêm 1 hàng trống
                    }
                };

                ViewBag.Products = await _orderService.GetAllProductsAsync();
                ViewBag.Customers = await _orderService.GetAllCustomersAsync();

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi hiển thị trang tạo đơn hàng");
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Hiển thị form tạo đơn hàng trong Modal (Partial View)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> CreateModal()
        {
            try
            {
                var model = new CreateOrderViewModel
                {
                    OrderItems = new List<OrderItemViewModel>
                    {
                        new OrderItemViewModel()
                    }
                };

                ViewBag.Products = await _orderService.GetAllProductsAsync();
                ViewBag.Customers = await _orderService.GetAllCustomersAsync();

                return PartialView("_CreateModal", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi hiển thị modal tạo đơn hàng");
                return BadRequest("Có lỗi xảy ra: " + ex.Message);
            }
        }

        /// <summary>
        /// Lưu đơn hàng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderViewModel model)
        {
            try
            {
                // Loại bỏ các sản phẩm trống
                model.OrderItems = model.OrderItems
                    .Where(x => x.ProductId > 0 && x.Quantity > 0)
                    .ToList();

                if (!model.OrderItems.Any())
                {
                    ModelState.AddModelError("", "Vui lòng thêm ít nhất một sản phẩm vào đơn hàng.");
                    ViewBag.Products = await _orderService.GetAllProductsAsync();
                    ViewBag.Customers = await _orderService.GetAllCustomersAsync();
                    return View(model);
                }

                // Kiểm tra tồn kho
                foreach (var item in model.OrderItems)
                {
                    var product = await _orderService.GetProductByIdAsync(item.ProductId);
                    if (product == null)
                    {
                        ModelState.AddModelError("", $"Sản phẩm ID {item.ProductId} không tồn tại.");
                    }
                    else if (product.Quantity < item.Quantity)
                    {
                        ModelState.AddModelError("", 
                            $"Sản phẩm '{product.ProductName}' không đủ tồn kho. Còn lại: {product.Quantity}");
                    }
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.Products = await _orderService.GetAllProductsAsync();
                    ViewBag.Customers = await _orderService.GetAllCustomersAsync();
                    return View(model);
                }

                // Lấy ID nhân viên từ session hoặc mặc định là 1
                int employeeId = HttpContext.Session.GetInt32("EmployeeId") ?? 1;

                // Tạo đơn hàng
                var order = await _orderService.CreateOrderAsync(model, employeeId);

                TempData["Success"] = $"Tạo đơn hàng thành công! Mã đơn hàng: {order.OrderId}";
                return RedirectToAction("Invoice", new { id = order.OrderId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo đơn hàng");
                ModelState.AddModelError("", "Lỗi tạo đơn hàng: " + ex.Message);
                ViewBag.Products = await _orderService.GetAllProductsAsync();
                ViewBag.Customers = await _orderService.GetAllCustomersAsync();
                return View(model);
            }
        }

        /// <summary>
        /// API lấy giá sản phẩm
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetProductPrice(int productId)
        {
            try
            {
                var product = await _orderService.GetProductByIdAsync(productId);
                if (product == null)
                {
                    return Json(new { success = false, message = "Sản phẩm không tồn tại" });
                }

                return Json(new
                {
                    success = true,
                    price = product.Price,
                    quantity = product.Quantity,
                    productName = product.ProductName
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// API tìm khách hàng theo số điện thoại
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetCustomerByPhone(string phone)
        {
            try
            {
                if (string.IsNullOrEmpty(phone))
                {
                    return Json(new { success = false, message = "Vui lòng nhập số điện thoại" });
                }

                var customer = await _orderService.GetCustomerByPhoneAsync(phone);
                if (customer == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy khách hàng" });
                }

                return Json(new
                {
                    success = true,
                    customerId = customer.CustomerId,
                    customerName = customer.CustomerName,
                    phone = customer.Phone,
                    email = customer.Email ?? "",
                    address = customer.Address ?? ""
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Hiển thị hóa đơn
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Invoice(int id)
        {
            try
            {
                var orderDetail = await _orderService.GetOrderDetailsAsync(id);
                return View(orderDetail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy chi tiết đơn hàng");
                TempData["Error"] = "Không tìm thấy đơn hàng";
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// In hóa đơn (PDF)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> PrintInvoice(int id)
        {
            try
            {
                var orderDetail = await _orderService.GetOrderDetailsAsync(id);
                return View("Invoice", orderDetail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi in hóa đơn");
                return RedirectToAction("Invoice", new { id });
            }
        }

        /// <summary>
        /// Xóa đơn hàng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _orderService.DeleteOrderAsync(id);
                if (result)
                {
                    TempData["Success"] = "Xóa đơn hàng thành công!";
                }
                else
                {
                    TempData["Error"] = "Không tìm thấy đơn hàng";
                }
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xóa đơn hàng");
                TempData["Error"] = "Lỗi xóa đơn hàng: " + ex.Message;
                return RedirectToAction("Invoice", new { id });
            }
        }
    }
}
