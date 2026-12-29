using System.ComponentModel.DataAnnotations;

namespace QuanLyCuaHang.DataAccess.Utilities;

/// <summary>Ngoại lệ chứa toàn bộ lỗi kiểm tra hợp lệ của một thực thể.</summary>
public sealed class EntityValidationException(IReadOnlyList<ValidationResult> errors)
    : ValidationException(string.Join(Environment.NewLine, errors.Select(x => x.ErrorMessage)))
{
    public IReadOnlyList<ValidationResult> Errors { get; } = errors;
}

public static class EntityValidator
{
    public static void ThrowIfInvalid(List<ValidationResult>? errors)
    {
        if (errors is { Count: > 0 })
            throw new EntityValidationException(errors);
    }
}
