using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.DataAccess;

public interface IImportReceiptDetailDAO
{
    Task AddAsync(ImportReceiptDetail entity);
}
