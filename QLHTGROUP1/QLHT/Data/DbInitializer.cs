using QuanLyBanThuoc.Models;
using System;
using System.Linq;

namespace QuanLyBanThuoc.Data
{
    public static class DbInitializer
    {
        public static void Initialize(QuanLyBanThuocContext context)
        {
            // Tạo database nếu chưa tồn tại
            context.Database.EnsureCreated();

            // Nếu database đã có dữ liệu, thoát
            if (context.Categories.Any())
            {
                return;
            }

            // Thêm dữ liệu mẫu - Danh mục
            var categories = new Category[]
            {
                new Category { CategoryName = "Sữa rửa mặt", Description = "Các sản phẩm sữa rửa mặt" },
                new Category { CategoryName = "Mặt nạ", Description = "Các loại mặt nạ skincare" },
                new Category { CategoryName = "Kem dưỡng", Description = "Kem dưỡng da" },
                new Category { CategoryName = "Serum", Description = "Các loại serum chăm sóc da" },
                new Category { CategoryName = "Toner", Description = "Nước hoa hồng" }
            };

            foreach (Category c in categories)
            {
                context.Categories.Add(c);
            }
            context.SaveChanges();

            // Thêm dữ liệu mẫu - Nhà cung cấp
            var suppliers = new Supplier[]
            {
                new Supplier { SupplierName = "Công ty TNHH Mỹ phẩm A", SupplierAddress = "123 Đường Nguyễn Huệ, Q.1, HCM", Phone = "0283333333", Email = "contact@suppliea.vn" },
                new Supplier { SupplierName = "Công ty TNHH Mỹ phẩm B", SupplierAddress = "456 Đường Lê Lợi, Q.1, HCM", Phone = "0283334444", Email = "contact@supplieb.vn" },
                new Supplier { SupplierName = "Công ty TNHH Mỹ phẩm C", SupplierAddress = "789 Đường Trần Hưng Đạo, Q.5, HCM", Phone = "0283335555", Email = "contact@suppliec.vn" }
            };

            foreach (Supplier s in suppliers)
            {
                context.Suppliers.Add(s);
            }
            context.SaveChanges();

            // Thêm dữ liệu mẫu - Sản phẩm
            var products = new Product[]
            {
                new Product 
                { 
                    ProductName = "Sữa rửa mặt Cetaphil", 
                    Description = "Sữa rửa mặt cho da nhạy cảm",
                    Price = 150000,
                    Quantity = 50,
                    CategoryId = 1,
                    SupplierId = 1
                },
                new Product 
                { 
                    ProductName = "Mặt nạ giấy Mediheal", 
                    Description = "Mặt nạ giấy tinh chất thiên nhiên",
                    Price = 25000,
                    Quantity = 100,
                    CategoryId = 2,
                    SupplierId = 2
                },
                new Product 
                { 
                    ProductName = "Kem dưỡng ẩm Olay", 
                    Description = "Kem dưỡng ẩm chuyên sâu",
                    Price = 180000,
                    Quantity = 30,
                    CategoryId = 3,
                    SupplierId = 1
                },
                new Product 
                { 
                    ProductName = "Serum Vitamin C", 
                    Description = "Serum làm sáng da",
                    Price = 200000,
                    Quantity = 40,
                    CategoryId = 4,
                    SupplierId = 3
                },
                new Product 
                { 
                    ProductName = "Toner làm sạch", 
                    Description = "Nước hoa hồng làm sạch lỗ chân lông",
                    Price = 120000,
                    Quantity = 60,
                    CategoryId = 5,
                    SupplierId = 2
                }
            };

            foreach (Product p in products)
            {
                context.Products.Add(p);
            }
            context.SaveChanges();

            // Thêm vai trò (Role)
            var roles = new Role[]
            {
                new Role { RoleName = "Admin", Description = "Quản trị viên hệ thống" },
                new Role { RoleName = "Employee", Description = "Nhân viên" },
                new Role { RoleName = "Customer", Description = "Khách hàng" }
            };

            foreach (Role r in roles)
            {
                context.Roles.Add(r);
            }
            context.SaveChanges();

            // Thêm người dùng (User)
            var users = new User[]
            {
                new User 
                { 
                    Username = "admin", 
                    Password = "admin123",
                    FullName = "Quản trị viên",
                    Email = "admin@cosmetic.vn",
                    Phone = "0901111111",
                    RoleId = 1,
                    Status = true
                },
                new User 
                { 
                    Username = "employee1", 
                    Password = "emp123",
                    FullName = "Nguyễn Văn A",
                    Email = "employee1@cosmetic.vn",
                    Phone = "0902222222",
                    RoleId = 2,
                    Status = true
                },
                new User 
                { 
                    Username = "customer1", 
                    Password = "cust123",
                    FullName = "Trần Thị B",
                    Email = "customer1@email.com",
                    Phone = "0903333333",
                    RoleId = 3,
                    Status = true
                }
            };

            foreach (User u in users)
            {
                context.Users.Add(u);
            }
            context.SaveChanges();

            // Thêm khách hàng (Customer)
            var customers = new Customer[]
            {
                new Customer 
                { 
                    UserId = 3,
                    CustomerName = "Trần Thị B",
                    Address = "123 Nguyễn Huệ, Q.1, HCM",
                    Phone = "0903333333",
                    Email = "customer1@email.com",
                    JoinDate = DateTime.Now
                },
                new Customer 
                { 
                    CustomerName = "Lê Văn C",
                    Address = "456 Lê Lợi, Q.1, HCM",
                    Phone = "0904444444",
                    Email = "customer2@email.com",
                    JoinDate = DateTime.Now.AddDays(-30)
                },
                new Customer 
                { 
                    CustomerName = "Phạm Thị D",
                    Address = "789 Trần Hưng Đạo, Q.5, HCM",
                    Phone = "0905555555",
                    Email = "customer3@email.com",
                    JoinDate = DateTime.Now.AddDays(-60)
                },
                new Customer 
                { 
                    CustomerName = "Hoàng Văn E",
                    Address = "321 Nguyễn Thái Học, Q.3, HCM",
                    Phone = "0906666666",
                    Email = "customer4@email.com",
                    JoinDate = DateTime.Now.AddDays(-15)
                },
                new Customer 
                { 
                    CustomerName = "Võ Thị F",
                    Address = "654 Đường 3/2, Q.10, HCM",
                    Phone = "0907777777",
                    Email = "customer5@email.com",
                    JoinDate = DateTime.Now.AddDays(-45)
                }
            };

            foreach (Customer c in customers)
            {
                context.Customers.Add(c);
            }
            context.SaveChanges();

            // Thêm nhân viên (Employee)
            var employees = new Employee[]
            {
                new Employee 
                { 
                    UserId = 2,
                    EmployeeName = "Nguyễn Văn A",
                    Position = "Nhân viên bán hàng",
                    Department = "Bán hàng",
                    HireDate = DateTime.Now.AddYears(-1),
                    Salary = 8000000
                },
                new Employee 
                { 
                    EmployeeName = "Trương Thị G",
                    Position = "Nhân viên kho",
                    Department = "Kho hàng",
                    HireDate = DateTime.Now.AddYears(-2),
                    Salary = 7500000
                },
                new Employee 
                { 
                    EmployeeName = "Đặng Văn H",
                    Position = "Quản lý bán hàng",
                    Department = "Bán hàng",
                    HireDate = DateTime.Now.AddYears(-3),
                    Salary = 12000000
                },
                new Employee 
                { 
                    EmployeeName = "Nông Thị I",
                    Position = "Nhân viên kiểm kho",
                    Department = "Kho hàng",
                    HireDate = DateTime.Now.AddMonths(-8),
                    Salary = 7000000
                }
            };

            foreach (Employee e in employees)
            {
                context.Employees.Add(e);
            }
            context.SaveChanges();

            // Thêm sản phẩm mẫu bổ sung
            var moreProducts = new Product[]
            {
                new Product 
                { 
                    ProductName = "Kem chống nắng SPF 50", 
                    Description = "Kem chống nắng bảo vệ tối đa",
                    Price = 250000,
                    Quantity = 45,
                    CategoryId = 3,
                    SupplierId = 1
                },
                new Product 
                { 
                    ProductName = "Nước tẩy trang", 
                    Description = "Nước tẩy trang toàn diện",
                    Price = 95000,
                    Quantity = 80,
                    CategoryId = 1,
                    SupplierId = 2
                },
                new Product 
                { 
                    ProductName = "Kem mắt chống lão hóa", 
                    Description = "Kem đặc trị vùng mắt",
                    Price = 180000,
                    Quantity = 25,
                    CategoryId = 3,
                    SupplierId = 3
                },
                new Product 
                { 
                    ProductName = "Mặt nạ đất sét", 
                    Description = "Mặt nạ làm sạch sâu",
                    Price = 55000,
                    Quantity = 120,
                    CategoryId = 2,
                    SupplierId = 1
                },
                new Product 
                { 
                    ProductName = "Serum dưỡng ẩm", 
                    Description = "Serum cấp ẩm chuyên sâu",
                    Price = 175000,
                    Quantity = 35,
                    CategoryId = 4,
                    SupplierId = 2
                },
                new Product 
                { 
                    ProductName = "Essence dùng hàng ngày", 
                    Description = "Essence chống oxy hóa",
                    Price = 145000,
                    Quantity = 50,
                    CategoryId = 5,
                    SupplierId = 3
                },
                new Product 
                { 
                    ProductName = "Kem ban đêm", 
                    Description = "Kem dưỡng đêm sâu",
                    Price = 220000,
                    Quantity = 40,
                    CategoryId = 3,
                    SupplierId = 1
                },
                new Product 
                { 
                    ProductName = "Mặt nạ lọc dầu", 
                    Description = "Mặt nạ cho da dầu",
                    Price = 45000,
                    Quantity = 90,
                    CategoryId = 2,
                    SupplierId = 2
                },
                new Product 
                { 
                    ProductName = "Serum chống lão hóa", 
                    Description = "Serum giàu chất chống oxy hóa",
                    Price = 280000,
                    Quantity = 22,
                    CategoryId = 4,
                    SupplierId = 3
                },
                new Product 
                { 
                    ProductName = "Toner cân bằng pH", 
                    Description = "Nước cân bằng độ pH",
                    Price = 135000,
                    Quantity = 65,
                    CategoryId = 5,
                    SupplierId = 1
                }
            };

            foreach (Product p in moreProducts)
            {
                context.Products.Add(p);
            }
            context.SaveChanges();

            // Thêm đơn hàng (Order)
            var orders = new Order[]
            {
                new Order 
                { 
                    CustomerId = 1,
                    EmployeeId = 1,
                    OrderDate = DateTime.Now.AddDays(-10),
                    TotalAmount = 425000,
                    Status = "Hoàn thành",
                    Note = "Giao hàng thành công"
                },
                new Order 
                { 
                    CustomerId = 2,
                    EmployeeId = 1,
                    OrderDate = DateTime.Now.AddDays(-8),
                    TotalAmount = 270000,
                    Status = "Hoàn thành",
                    Note = "Giao hàng thành công"
                },
                new Order 
                { 
                    CustomerId = 3,
                    EmployeeId = 2,
                    OrderDate = DateTime.Now.AddDays(-5),
                    TotalAmount = 520000,
                    Status = "Đang xử lý",
                    Note = "Đang chuẩn bị hàng"
                },
                new Order 
                { 
                    CustomerId = 4,
                    EmployeeId = 1,
                    OrderDate = DateTime.Now.AddDays(-3),
                    TotalAmount = 350000,
                    Status = "Hoàn thành",
                    Note = "Giao hàng thành công"
                },
                new Order 
                { 
                    CustomerId = 5,
                    EmployeeId = 3,
                    OrderDate = DateTime.Now.AddDays(-1),
                    TotalAmount = 625000,
                    Status = "Chờ xác nhận",
                    Note = "Chờ khách hàng xác nhận"
                },
                new Order 
                { 
                    CustomerId = 1,
                    EmployeeId = 2,
                    OrderDate = DateTime.Now.AddDays(-15),
                    TotalAmount = 380000,
                    Status = "Hoàn thành",
                    Note = "Giao hàng thành công"
                }
            };

            foreach (Order o in orders)
            {
                context.Orders.Add(o);
            }
            context.SaveChanges();

            // Thêm chi tiết đơn hàng (OrderDetail)
            var orderDetails = new OrderDetail[]
            {
                // Chi tiết đơn hàng 1
                new OrderDetail { OrderId = 1, ProductId = 1, Quantity = 2, Price = 150000 },
                new OrderDetail { OrderId = 1, ProductId = 2, Quantity = 1, Price = 25000 },
                new OrderDetail { OrderId = 1, ProductId = 4, Quantity = 5, Price = 55000 },

                // Chi tiết đơn hàng 2
                new OrderDetail { OrderId = 2, ProductId = 3, Quantity = 1, Price = 180000 },
                new OrderDetail { OrderId = 2, ProductId = 7, Quantity = 1, Price = 220000 },

                // Chi tiết đơn hàng 3
                new OrderDetail { OrderId = 3, ProductId = 5, Quantity = 2, Price = 200000 },
                new OrderDetail { OrderId = 3, ProductId = 9, Quantity = 1, Price = 280000 },
                new OrderDetail { OrderId = 3, ProductId = 2, Quantity = 2, Price = 25000 },

                // Chi tiết đơn hàng 4
                new OrderDetail { OrderId = 4, ProductId = 6, Quantity = 2, Price = 145000 },
                new OrderDetail { OrderId = 4, ProductId = 8, Quantity = 3, Price = 45000 },

                // Chi tiết đơn hàng 5
                new OrderDetail { OrderId = 5, ProductId = 1, Quantity = 3, Price = 150000 },
                new OrderDetail { OrderId = 5, ProductId = 3, Quantity = 1, Price = 180000 },
                new OrderDetail { OrderId = 5, ProductId = 10, Quantity = 2, Price = 135000 },

                // Chi tiết đơn hàng 6
                new OrderDetail { OrderId = 6, ProductId = 4, Quantity = 4, Price = 55000 },
                new OrderDetail { OrderId = 6, ProductId = 5, Quantity = 1, Price = 200000 }
            };

            foreach (OrderDetail od in orderDetails)
            {
                context.OrderDetails.Add(od);
            }
            context.SaveChanges();
        }
    }
}
