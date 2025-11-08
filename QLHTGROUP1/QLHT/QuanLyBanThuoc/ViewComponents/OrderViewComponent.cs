using Microsoft.AspNetCore.Mvc;
using QuanLyBanThuoc.Data;
using QuanLyBanThuoc.Models;
namespace QuanLyBanThuoc.ViewComponents
{
    public class OrderViewComponent:ViewComponent
    {
        QuanLyBanThuocContext db;
        List<Order> orders;
        public OrderViewComponent(QuanLyBanThuocContext _context)
        {
            db = _context;
            orders = db.Orders.ToList();
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {


            return View("RenderOrder", orders);
        }

    }
}
