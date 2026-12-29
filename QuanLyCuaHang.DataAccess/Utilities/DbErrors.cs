using Microsoft.Data.SqlClient;

namespace QuanLyCuaHang.DataAccess.Utilities;

/// <summary>Nhận diện lỗi SQL Server để hiển thị thông báo dễ hiểu.</summary>
public static class DbErrors
{
    private const int Deadlock = 1205;
    private const int Timeout = -2;

    /// <summary>True khi dữ liệu đang bị máy khác giữ khóa, thử lại sau là được.</summary>
    public static bool IsBusy(Exception exception)
    {
        for (Exception? ex = exception; ex is not null; ex = ex.InnerException)
            if (ex is SqlException { Number: Deadlock or Timeout })
                return true;
        return false;
    }
}
