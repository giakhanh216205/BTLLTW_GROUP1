using Microsoft.AspNetCore.Mvc;

namespace QuanLyBanThuoc.ViewComponents
{
    [ViewComponent(Name = "OrderNew")]
    public class OrderNewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
