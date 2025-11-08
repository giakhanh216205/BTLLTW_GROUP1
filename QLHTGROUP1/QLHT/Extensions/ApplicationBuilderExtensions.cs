using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyBanThuoc.Data;

namespace QuanLyBanThuoc.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static void UseDataInitializer(this WebApplicationBuilder builder)
        {
            using (var scope = builder.Services.BuildServiceProvider().CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<QuanLyBanThuocContext>();

                // Áp dụng migration
                context.Database.Migrate();

                // Khởi tạo dữ liệu
                DbInitializer.Initialize(context);
            }
        }

        public static void ApplyMigrations(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<QuanLyBanThuocContext>();

                try
                {
                    context.Database.Migrate();
                }
                catch (Exception ex)
                {
                    // Log the error or handle it appropriately
                    Console.WriteLine($"Error applying migrations: {ex.Message}");
                }
            }
        }
    }
}
