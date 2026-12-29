using System.ComponentModel.DataAnnotations;

namespace QuanLyCuaHang.DataAccess.Entities;

/// <summary>
/// Lớp cơ sở cung cấp phương thức kiểm tra hợp lệ dùng chung cho mọi thực thể.
/// </summary>
public abstract class EntityBase
{
    /// <summary>Trả về null khi hợp lệ, ngược lại trả danh sách lỗi.</summary>
    public List<ValidationResult>? IsInValid()
    {
        var context = new ValidationContext(this);
        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(this, context, results, validateAllProperties: true);
        return isValid ? null : results;
    }
}
