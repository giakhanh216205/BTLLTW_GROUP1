using Microsoft.AspNetCore.Mvc;
using QuanLyBanThuoc.Data;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanThuoc.ViewComponents
{
    public class DashboardViewComponent : ViewComponent
    {
        private readonly QuanLyBanThuocContext _context;

        public DashboardViewComponent(QuanLyBanThuocContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                // Lấy thống kê từ database
                var totalOrders = await _context.Orders.CountAsync();
                var totalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount ?? 0);
                var totalCustomers = await _context.Customers.CountAsync();
                var totalProducts = await _context.Products.CountAsync();

                // Thống kê theo trạng thái
                var completedOrders = await _context.Orders
                    .Where(o => o.Status == "Hoàn thành")
                    .CountAsync();

                var pendingOrders = await _context.Orders
                    .Where(o => o.Status == "Chờ xác nhận" || o.Status == "Đã xuất hóa đơn")
                    .CountAsync();

                var processingOrders = await _context.Orders
                    .Where(o => o.Status == "Đang xử lý")
                    .CountAsync();

                // Tổng số sản phẩm bán ra
                var totalItemsSold = await _context.OrderDetails.SumAsync(od => od.Quantity);

                // Khách hàng mới trong tháng này
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;
                var newCustomersThisMonth = await _context.Customers
                    .Where(c => c.JoinDate.HasValue && 
                           c.JoinDate.Value.Month == currentMonth && 
                           c.JoinDate.Value.Year == currentYear)
                    .CountAsync();

                var viewModel = new DashboardViewModel
                {
                    TotalOrders = totalOrders,
                    TotalRevenue = totalRevenue,
                    TotalCustomers = totalCustomers,
                    TotalProducts = totalProducts,
                    CompletedOrders = completedOrders,
                    PendingOrders = pendingOrders,
                    ProcessingOrders = processingOrders,
                    TotalItemsSold = totalItemsSold,
                    NewCustomersThisMonth = newCustomersThisMonth
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Log error nếu cần
                Console.WriteLine($"Error in DashboardViewComponent: {ex.Message}");
                
                return View(new DashboardViewModel());
            }
        }
    }

    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalProducts { get; set; }
        public int CompletedOrders { get; set; }
        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int TotalItemsSold { get; set; }
        public int NewCustomersThisMonth { get; set; }
    }
}
