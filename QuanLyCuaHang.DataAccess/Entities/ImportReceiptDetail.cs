using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHang.DataAccess.Entities;

/// <summary>Một dòng trong phiếu nhập. UnitCost là giá nhập, không phải giá bán.</summary>
[Table("ImportReceiptDetails")]
public class ImportReceiptDetail : EntityBase
{
    [Display(Name = "Mã phiếu nhập")]
    public int ReceiptId { get; set; }

    [Required(ErrorMessage = "Sản phẩm không được để trống.")]
    [StringLength(20)]
    [Display(Name = "Mã sản phẩm")]
    public string ProductId { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Số lượng nhập phải lớn hơn 0.")]
    [Display(Name = "Số lượng")]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "1", "1000000000", ErrorMessage = "Giá nhập phải từ 1 đến 1 tỷ.")]
    [Display(Name = "Giá nhập")]
    public decimal UnitCost { get; set; }

    [ForeignKey(nameof(ReceiptId))]
    public virtual ImportReceipt? Receipt { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product? Product { get; set; }
}
