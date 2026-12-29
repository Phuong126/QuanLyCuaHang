using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHang.DataAccess.Entities;

/// <summary>Hãng sản xuất (Apple, Samsung, Dell...).</summary>
[Table("Brands")]
public class Brand : EntityBase
{
    [Key]
    [Required(ErrorMessage = "Mã hãng không được để trống.")]
    [StringLength(10)]
    [RegularExpression("^HG[0-9]{3}$", ErrorMessage = "Mã hãng phải có dạng HGxxx.")]
    [Display(Name = "Mã hãng")]
    public string BrandId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên hãng không được để trống.")]
    [StringLength(100, ErrorMessage = "Tên hãng tối đa 100 ký tự.")]
    [Display(Name = "Tên hãng")]
    public string Name { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Quốc gia tối đa 100 ký tự.")]
    [Display(Name = "Quốc gia")]
    public string? Country { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
