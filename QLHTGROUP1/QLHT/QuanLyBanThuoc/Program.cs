using Microsoft.EntityFrameworkCore;
using QuanLyBanThuoc.Data;
using QuanLyBanThuoc.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<QuanLyBanThuocContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QuanLyBanThuocContext")));
builder.Services.AddControllersWithViews();

// Đăng ký OrderService
builder.Services.AddScoped<IOrderService, OrderService>();

// Thêm cấu hình session trước khi gọi builder.Build()
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(24 * 30); // Thời gian tồn tại lâu
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Tăng giới hạn kích thước upload file
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 52428800; // 50MB
    options.ValueLengthLimit = 4194304; // 4MB
    options.MultipartHeadersLengthLimit = 16384; // 16KB
});

// Tăng giới hạn kích thước request
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 52428800; // 50MB
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Đặt UseSession sau UseRouting và trước UseAuthorization
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
