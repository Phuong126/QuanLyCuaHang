using Microsoft.EntityFrameworkCore.Design;
using QuanLyCuaHang.DataAccess;

namespace QuanLyCuaHang.View;

/// <summary>Cho phép dotnet ef tạo StoreDbContext với chuỗi kết nối trong App.config.</summary>
public sealed class StoreDesignTimeFactory : IDesignTimeDbContextFactory<StoreDbContext>
{
    public StoreDbContext CreateDbContext(string[] args) => new();
}
