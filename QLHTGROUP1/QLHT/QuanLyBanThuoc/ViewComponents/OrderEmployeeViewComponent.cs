using Microsoft.AspNetCore.Mvc;
using QuanLyBanThuoc.Data;
using QuanLyBanThuoc.Models;
namespace QuanLyBanThuoc.ViewComponents
{
    public class OrderEmployeeViewComponent : ViewComponent
    {
        QuanLyBanThuocContext db;
        List<Order> orders;
        public OrderEmployeeViewComponent(QuanLyBanThuocContext _context)
        {
            db = _context;
            orders = db.Orders.ToList();
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {


            return View("RenderOrderEmployee", orders);
        }

    }
}
