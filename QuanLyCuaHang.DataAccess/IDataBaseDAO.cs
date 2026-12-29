namespace QuanLyCuaHang.DataAccess;

/// <summary>Quản lý giao tác trên DbContext dùng chung trong một scope.</summary>
public interface IDataBaseDAO
{
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
