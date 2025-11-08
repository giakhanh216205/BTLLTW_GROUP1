# Script để tạo migration và cập nhật database
# Chạy script này trong Package Manager Console hoặc cmd

# 1. Tạo migration mới (chạy lần đầu)
# Uncomment dòng dưới để tạo migration
# dotnet ef migrations add InitialCreate

# 2. Cập nhật database
# dotnet ef database update

# Hoặc nếu bạn muốn xóa database cũ và tạo mới:
# dotnet ef database drop
# dotnet ef database update

# Script full process:
Write-Host "Bắt đầu tạo/cập nhật database..." -ForegroundColor Green

# Kiểm tra xem dotnet ef có được cài đặt không
dotnet ef --version

if ($LASTEXITCODE -ne 0) {
    Write-Host "Cài đặt Entity Framework Core CLI..." -ForegroundColor Yellow
    dotnet tool install --global dotnet-ef
}

Write-Host "Tạo migration mới..." -ForegroundColor Yellow
dotnet ef migrations add InitialCreate

Write-Host "Cập nhật database..." -ForegroundColor Yellow
dotnet ef database update

Write-Host "Hoàn tất! Database đã được tạo." -ForegroundColor Green
