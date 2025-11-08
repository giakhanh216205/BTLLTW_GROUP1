using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanThuoc.Data;
using QuanLyBanThuoc.Models;

namespace QuanLyBanThuoc.ViewComponents
{
    public class CategoryEmployeeViewComponent : ViewComponent
    {
        private readonly QuanLyBanThuocContext _context;

        public CategoryEmployeeViewComponent(QuanLyBanThuocContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            
            var categories = await _context.Categories
                .Include(c => c.Products) 
                .ToListAsync();

            return View("RenderCategoryEmployee", categories); 
        }
    }
}
