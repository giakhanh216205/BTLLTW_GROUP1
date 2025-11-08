using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyBanThuoc.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public int? UserId { get; set; }

    [Required(ErrorMessage = "Tên nhân viên là bắt buộc.")]
    [StringLength(100, ErrorMessage = "Tên nhân viên không được vượt quá 100 ký tự.")]
    public string EmployeeName { get; set; } = null!;

    [StringLength(100, ErrorMessage = "Vị trí không được vượt quá 100 ký tự.")]
    public string? Position { get; set; }

    [StringLength(100, ErrorMessage = "Bộ phận không được vượt quá 100 ký tự.")]
    public string? Department { get; set; }

    [DataType(DataType.Date)]
    public DateTime? HireDate { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Lương phải không âm.")]
    public decimal Salary { get; set; }

    public virtual User? User { get; set; }
}
