using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHang.DataAccess.Entities;

/// <summary>Phiếu nhập hàng từ nhà cung cấp.</summary>
[Table("ImportReceipts")]
public class ImportReceipt : EntityBase
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Display(Name = "Mã phiếu nhập")]
    public int ReceiptId { get; set; }

    [Required(ErrorMessage = "Nhà cung cấp không được để trống.")]
    [StringLength(150, ErrorMessage = "Nhà cung cấp tối đa 150 ký tự.")]
    [Display(Name = "Nhà cung cấp")]
    public string Supplier { get; set; } = string.Empty;

    [Display(Name = "Ngày nhập")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Range(typeof(decimal), "0", "1000000000000000", ErrorMessage = "Tổng tiền không hợp lệ.")]
    [Display(Name = "Tổng tiền")]
    public decimal TotalAmount { get; set; }

    [StringLength(250, ErrorMessage = "Ghi chú tối đa 250 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    public ICollection<ImportReceiptDetail> Details { get; set; } = new List<ImportReceiptDetail>();
}
