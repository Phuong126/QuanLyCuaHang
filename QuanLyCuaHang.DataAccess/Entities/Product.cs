using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHang.DataAccess.Entities;

/// <summary>Sản phẩm (điện thoại hoặc laptop). Quantity là số lượng tồn kho.</summary>
[Table("Products")]
public class Product : EntityBase
{
    [Key]
    [Required(ErrorMessage = "Mã sản phẩm không được để trống.")]
    [StringLength(20)]
    [RegularExpression("^SP[0-9]{4}$", ErrorMessage = "Mã sản phẩm phải có dạng SPxxxx.")]
    [Display(Name = "Mã sản phẩm")]
    public string ProductId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên sản phẩm không được để trống.")]
    [StringLength(200, ErrorMessage = "Tên sản phẩm tối đa 200 ký tự.")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [EnumDataType(typeof(ProductType), ErrorMessage = "Loại sản phẩm không hợp lệ.")]
    [Column(TypeName = "nvarchar(20)")]
    [Display(Name = "Loại")]
    public ProductType ProductType { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn hãng.")]
    [StringLength(10)]
    [Display(Name = "Mã hãng")]
    public string BrandId { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Giá phải từ 0 đến 1 tỷ.")]
    [Display(Name = "Giá bán")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Tồn kho")]
    public int Quantity { get; set; }

    [StringLength(500, ErrorMessage = "Cấu hình tối đa 500 ký tự.")]
    [Display(Name = "Cấu hình")]
    public string? Specs { get; set; }

    [Display(Name = "Đang kinh doanh")]
    public bool IsActive { get; set; } = true;

    /// <summary>SQL Server tự đổi giá trị này mỗi lần sửa, dùng để phát hiện dữ liệu đã cũ.</summary>
    [Timestamp]
    public byte[]? RowVersion { get; set; }

    [ForeignKey(nameof(BrandId))]
    public virtual Brand? Brand { get; set; }
}
