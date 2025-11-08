using System.ComponentModel.DataAnnotations;

namespace QuanLyBanThuoc.Models
{
    public class CreateOrderViewModel
    {
        // Thông tin khách hàng
        [Display(Name = "Khách hàng")]
        public int? CustomerId { get; set; }

        [Required(ErrorMessage = "Tên khách hàng là bắt buộc.")]
        [StringLength(100, ErrorMessage = "Tên khách hàng không được vượt quá 100 ký tự.")]
        [Display(Name = "Tên khách hàng")]
        public string CustomerName { get; set; } = null!;

        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự.")]
        [Display(Name = "Địa chỉ")]
        public string? Address { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        [StringLength(20, ErrorMessage = "Số điện thoại không được vượt quá 20 ký tự.")]
        [Display(Name = "Số điện thoại")]
        public string? Phone { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự.")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        // Chi tiết đơn hàng
        [Display(Name = "Sản phẩm")]
        public List<OrderItemViewModel> OrderItems { get; set; } = new List<OrderItemViewModel>();

        // Tính toán tự động
        [Display(Name = "Tổng tiền")]
        public decimal TotalAmount { get; set; }

        [StringLength(50)]
        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }
    }

    public class OrderItemViewModel
    {
        [Required(ErrorMessage = "Sản phẩm là bắt buộc.")]
        [Display(Name = "Sản phẩm")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Số lượng là bắt buộc.")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0.")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        // Thông tin để hiển thị
        public string? ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
    }

    public class OrderDetailViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public List<OrderItemDetail> Items { get; set; } = new List<OrderItemDetail>();
        public decimal TotalAmount { get; set; }
        public string? Status { get; set; }
        public string? Note { get; set; }
    }

    public class OrderItemDetail
    {
        public string ProductName { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
    }
}
