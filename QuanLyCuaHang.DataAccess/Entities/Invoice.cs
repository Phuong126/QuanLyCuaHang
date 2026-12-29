using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHang.DataAccess.Entities;

/// <summary>Hóa đơn bán hàng.</summary>
[Table("Invoices")]
public class Invoice : EntityBase
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Display(Name = "Mã hóa đơn")]
    public int InvoiceId { get; set; }

    [Required(ErrorMessage = "Khách hàng không được để trống.")]
    [StringLength(10)]
    [Display(Name = "Mã khách hàng")]
    public string CustomerId { get; set; } = string.Empty;

    [Display(Name = "Ngày lập")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Range(typeof(decimal), "0", "1000000000000", ErrorMessage = "Tổng tiền không hợp lệ.")]
    [Display(Name = "Tổng tiền")]
    public decimal TotalAmount { get; set; }

    [StringLength(250, ErrorMessage = "Ghi chú tối đa 250 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public virtual Customer? Customer { get; set; }

    public ICollection<InvoiceDetail> Details { get; set; } = new List<InvoiceDetail>();
}
