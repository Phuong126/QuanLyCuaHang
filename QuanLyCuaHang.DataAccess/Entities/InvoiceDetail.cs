using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHang.DataAccess.Entities;

/// <summary>Một dòng trong hóa đơn. UnitPrice là giá tại thời điểm bán.</summary>
[Table("InvoiceDetails")]
public class InvoiceDetail : EntityBase
{
    [Display(Name = "Mã hóa đơn")]
    public int InvoiceId { get; set; }

    [Required(ErrorMessage = "Sản phẩm không được để trống.")]
    [StringLength(20)]
    [Display(Name = "Mã sản phẩm")]
    public string ProductId { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0.")]
    [Display(Name = "Số lượng")]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Đơn giá không hợp lệ.")]
    [Display(Name = "Đơn giá")]
    public decimal UnitPrice { get; set; }

    [NotMapped]
    public decimal LineTotal => Quantity * UnitPrice;

    [ForeignKey(nameof(InvoiceId))]
    public virtual Invoice? Invoice { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product? Product { get; set; }
}
