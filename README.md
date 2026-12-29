# Quản lý cửa hàng điện thoại / laptop

Ứng dụng WinForms C# (.NET 10) gồm 3 project `View`, `Business`, `DataAccess`, lưu dữ liệu trên SQL Server qua EF Core Code First. Thiết kế chi tiết: `../PROJECT_DEFINITION.md`.

## Chạy ứng dụng

1. Mở `QuanLyCuaHang.sln` bằng Visual Studio 2022+ (hỗ trợ .NET 10), chọn `QuanLyCuaHang.View` làm startup project.
2. Sửa `Server=` trong `QuanLyCuaHang.View/App.config` cho đúng SQL Server trên máy (`.`, `.\SQLEXPRESS`, `(localdb)\MSSQLLocalDB`…).
3. Tạo CSDL (migration + dữ liệu mẫu) từ thư mục solution:

   ```powershell
   dotnet tool restore
   dotnet ef database update --project QuanLyCuaHang.DataAccess --startup-project QuanLyCuaHang.View
   ```

   Chạy lại lệnh `database update` mỗi khi nhận code có migration mới.

4. Chạy: `dotnet run --project QuanLyCuaHang.View` hoặc F5 trong Visual Studio.

> Nếu Windows báo "The filename or extension is too long", hãy đặt solution ở đường dẫn ngắn hơn (ví dụ `D:\QuanLyCuaHang`).

## Chức năng

| Màn hình | Người phụ trách | Nội dung |
|---|---|---|
| `frmSanPham` (+ `frmHang`) | Thành viên 1 | CRUD sản phẩm, lọc theo hãng/loại, quản lý hãng |
| `frmNhapHang` | Thành viên 1 | Lập phiếu nhập, **cộng tồn kho trong một transaction** |
| `frmBanHang` (+ `frmKhachHang`) | Thành viên 2 | Tìm/thêm khách, giỏ hàng, **thanh toán trong một transaction** |
| `frmHoaDon` | Thành viên 2 | Tra cứu hóa đơn theo ngày, xem chi tiết |

## Quy ước nghiệp vụ

- Lập hóa đơn ghi 3 bảng (`Invoices`, `InvoiceDetails`, `Products.Quantity`) trong một giao tác `Serializable`. Thiếu hàng ở bất kỳ dòng nào → hoàn tác toàn bộ.
- Nhập hàng ghi 3 bảng (`ImportReceipts`, `ImportReceiptDetails`, `Products.Quantity`) trong một giao tác. Tồn kho mỗi sản phẩm tối đa 100.000; giá nhập không đổi giá bán.
- Giá đổi sau khi thêm vào giỏ → app báo và cập nhật giỏ trước khi cho thanh toán lại.
- Sản phẩm bị sửa ở máy khác sau khi mở form → không cho lưu đè, phải bấm "Làm mới".
- Đơn giá chốt tại thời điểm bán. Sản phẩm đã bán hoặc đã nhập khi xóa sẽ chuyển sang "Ngừng kinh doanh".
- Không xóa được hãng còn sản phẩm, khách hàng đã có hóa đơn. Số điện thoại khách là duy nhất.
- Mã tự cấp: `HGxxx`, `SPxxxx`, `KHxxxx`; hóa đơn dùng số tự tăng.
