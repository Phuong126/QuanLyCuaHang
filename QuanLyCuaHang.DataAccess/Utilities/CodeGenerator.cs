namespace QuanLyCuaHang.DataAccess.Utilities;

/// <summary>Sinh mã kế tiếp dạng tiền tố + số, ví dụ SP0011.</summary>
public static class CodeGenerator
{
    public static string Next(string prefix, int digits, IEnumerable<string> existingIds)
    {
        int max = existingIds
            .Where(id => id.StartsWith(prefix, StringComparison.Ordinal))
            .Select(id => int.TryParse(id[prefix.Length..], out var n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max();
        return prefix + (max + 1).ToString(new string('0', digits));
    }
}
