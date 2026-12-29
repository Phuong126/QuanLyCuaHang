using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHang.DataAccess.Entities;

/// <summary>Khách hàng mua hàng tại cửa hàng.</summary>
[Table("Customers")]
public class Customer : EntityBase
{
    [Key]
    [Required(ErrorMessage = "Mã khách hàng không được để trống.")]
    [StringLength(10)]
    [RegularExpression("^KH[0-9]{4}$", ErrorMessage = "Mã khách hàng phải có dạng KHxxxx.")]
    [Display(Name = "Mã khách hàng")]
    public string CustomerId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Họ tên không được để trống.")]
    [StringLength(150, ErrorMessage = "Họ tên tối đa 150 ký tự.")]
    [Display(Name = "Họ tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại không được để trống.")]
    [StringLength(15)]
    [RegularExpression("^0[0-9]{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số, bắt đầu bằng 0.")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(150)]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(250, ErrorMessage = "Địa chỉ tối đa 250 ký tự.")]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }

    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
