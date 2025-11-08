using QuanLyBanThuoc.Data;
using QuanLyBanThuoc.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanThuoc.Services
{
    public interface IOrderService
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<List<Customer>> GetAllCustomersAsync();
        Task<Customer?> GetCustomerByIdAsync(int customerId);
        Task<Customer?> GetCustomerByPhoneAsync(string phone);
        Task<Product?> GetProductByIdAsync(int productId);
        Task<Order> CreateOrderAsync(CreateOrderViewModel model, int employeeId);
        Task<OrderDetailViewModel> GetOrderDetailsAsync(int orderId);
        Task<bool> DeleteOrderAsync(int orderId);
    }

    public class OrderService : IOrderService
    {
        private readonly QuanLyBanThuocContext _context;

        public OrderService(QuanLyBanThuocContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy danh sách tất cả sản phẩm
        /// </summary>
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Quantity > 0)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }

        /// <summary>
        /// Lấy danh sách tất cả khách hàng
        /// </summary>
        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers
                .OrderBy(c => c.CustomerName)
                .ToListAsync();
        }

        /// <summary>
        /// Lấy khách hàng theo ID
        /// </summary>
        public async Task<Customer?> GetCustomerByIdAsync(int customerId)
        {
            return await _context.Customers.FindAsync(customerId);
        }

        /// <summary>
        /// Lấy khách hàng theo số điện thoại
        /// </summary>
        public async Task<Customer?> GetCustomerByPhoneAsync(string phone)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.Phone == phone);
        }

        /// <summary>
        /// Lấy sản phẩm theo ID
        /// </summary>
        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await _context.Products.FindAsync(productId);
        }

        /// <summary>
        /// Tạo đơn hàng mới
        /// </summary>
        public async Task<Order> CreateOrderAsync(CreateOrderViewModel model, int employeeId)
        {
            // Bắt đầu transaction
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    Customer customer;

                    // Nếu chưa chọn khách hàng, tạo khách hàng mới
                    if (model.CustomerId == null || model.CustomerId == 0)
                    {
                        customer = new Customer
                        {
                            CustomerName = model.CustomerName,
                            Address = model.Address,
                            Phone = model.Phone,
                            Email = model.Email,
                            JoinDate = DateTime.Now
                        };

                        _context.Customers.Add(customer);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        customer = await _context.Customers.FindAsync(model.CustomerId);
                        if (customer == null)
                        {
                            throw new Exception("Khách hàng không tồn tại.");
                        }
                    }

                    // Tạo đơn hàng
                    var order = new Order
                    {
                        UserId = employeeId,
                        CustomerId = customer.CustomerId,
                        OrderDate = DateOnly.FromDateTime(DateTime.Now),
                        Status = "Đã xuất hóa đơn",
                        TotalAmount = 0
                    };

                    _context.Orders.Add(order);
                    await _context.SaveChangesAsync();

                    // Thêm chi tiết đơn hàng và tính tổng tiền
                    decimal totalAmount = 0;

                    foreach (var item in model.OrderItems)
                    {
                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product == null)
                        {
                            throw new Exception($"Sản phẩm ID {item.ProductId} không tồn tại.");
                        }

                        // Kiểm tra tồn kho
                        if (product.Quantity < item.Quantity)
                        {
                            throw new Exception($"Sản phẩm '{product.ProductName}' không đủ tồn kho. " +
                                $"Còn lại: {product.Quantity}, yêu cầu: {item.Quantity}");
                        }

                        // Tạo chi tiết đơn hàng
                        var orderDetail = new OrderDetail
                        {
                            OrderId = order.OrderId,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            Price = product.Price
                        };

                        _context.OrderDetails.Add(orderDetail);

                        // Cập nhật tồn kho
                        product.Quantity -= item.Quantity;

                        // Tính tổng tiền
                        totalAmount += orderDetail.Price * item.Quantity;
                    }

                    // Cập nhật tổng tiền cho đơn hàng
                    order.TotalAmount = totalAmount;
                    _context.Orders.Update(order);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return order;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception($"Lỗi tạo đơn hàng: {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// Lấy chi tiết đơn hàng để xuất hóa đơn
        /// </summary>
        public async Task<OrderDetailViewModel> GetOrderDetailsAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
            {
                throw new Exception("Đơn hàng không tồn tại.");
            }

            var viewModel = new OrderDetailViewModel
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate?.ToDateTime(new TimeOnly(0, 0, 0)) ?? DateTime.Now,
                TotalAmount = order.TotalAmount ?? 0,
                Status = order.Status,
                Note = ""
            };

            // Lấy thông tin khách hàng từ đơn hàng cũ
            // Nếu Order không có liên kết trực tiếp tới Customer, lấy từ bảng tìm kiếm
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == orderId);
            if (customer == null)
            {
                // Tìm khách hàng gần nhất có UserId = order.UserId
                var user = await _context.Users.FindAsync(order.UserId);
                if (user != null)
                {
                    viewModel.CustomerName = user.FullName ?? "N/A";
                    viewModel.Email = user.Email;
                    viewModel.Phone = user.Phone;
                }
            }
            else
            {
                viewModel.CustomerName = customer.CustomerName;
                viewModel.Address = customer.Address;
                viewModel.Phone = customer.Phone;
                viewModel.Email = customer.Email;
            }

            // Thêm chi tiết từng sản phẩm
            foreach (var detail in order.OrderDetails)
            {
                viewModel.Items.Add(new OrderItemDetail
                {
                    ProductName = detail.Product?.ProductName ?? "N/A",
                    Quantity = detail.Quantity,
                    UnitPrice = detail.Price,
                    SubTotal = detail.Price * detail.Quantity
                });
            }

            return viewModel;
        }

        /// <summary>
        /// Xóa đơn hàng
        /// </summary>
        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var order = await _context.Orders
                        .Include(o => o.OrderDetails)
                        .FirstOrDefaultAsync(o => o.OrderId == orderId);

                    if (order == null)
                    {
                        return false;
                    }

                    // Hoàn lại tồn kho
                    foreach (var detail in order.OrderDetails)
                    {
                        var product = await _context.Products.FindAsync(detail.ProductId);
                        if (product != null)
                        {
                            product.Quantity += detail.Quantity;
                        }
                    }

                    // Xóa chi tiết đơn hàng
                    _context.OrderDetails.RemoveRange(order.OrderDetails);

                    // Xóa đơn hàng
                    _context.Orders.Remove(order);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
    }
}
