using Microsoft.EntityFrameworkCore;
using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.DataAccess;

/// <summary>Dữ liệu mẫu được đưa vào migration đầu tiên.</summary>
internal static class SeedData
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>().HasData(
            new Brand { BrandId = "HG001", Name = "Apple", Country = "Mỹ" },
            new Brand { BrandId = "HG002", Name = "Samsung", Country = "Hàn Quốc" },
            new Brand { BrandId = "HG003", Name = "Xiaomi", Country = "Trung Quốc" },
            new Brand { BrandId = "HG004", Name = "Dell", Country = "Mỹ" },
            new Brand { BrandId = "HG005", Name = "ASUS", Country = "Đài Loan" },
            new Brand { BrandId = "HG006", Name = "Lenovo", Country = "Trung Quốc" });

        modelBuilder.Entity<Product>().HasData(
            P("SP0001", "iPhone 15 Pro Max 256GB", ProductType.DienThoai, "HG001", 29990000, 10, "A17 Pro, 8GB RAM, 6.7 inch"),
            P("SP0002", "iPhone 15 128GB", ProductType.DienThoai, "HG001", 19990000, 15, "A16, 6GB RAM, 6.1 inch"),
            P("SP0003", "Galaxy S24 Ultra 256GB", ProductType.DienThoai, "HG002", 27990000, 8, "Snapdragon 8 Gen 3, 12GB RAM"),
            P("SP0004", "Galaxy A55 5G 128GB", ProductType.DienThoai, "HG002", 9490000, 20, "Exynos 1480, 8GB RAM"),
            P("SP0005", "Xiaomi 14 256GB", ProductType.DienThoai, "HG003", 18990000, 12, "Snapdragon 8 Gen 3, 12GB RAM"),
            P("SP0006", "Redmi Note 13 128GB", ProductType.DienThoai, "HG003", 4890000, 30, "Snapdragon 685, 6GB RAM"),
            P("SP0007", "MacBook Air M3 13 inch", ProductType.Laptop, "HG001", 27490000, 6, "M3, 8GB, SSD 256GB"),
            P("SP0008", "Dell XPS 13 9340", ProductType.Laptop, "HG004", 38990000, 4, "Core Ultra 7, 16GB, SSD 512GB"),
            P("SP0009", "ASUS Vivobook 15", ProductType.Laptop, "HG005", 14490000, 10, "Core i5-12500H, 16GB, SSD 512GB"),
            P("SP0010", "Lenovo ThinkPad E14 Gen 5", ProductType.Laptop, "HG006", 21990000, 7, "Core i7-1355U, 16GB, SSD 512GB"));

        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = "KH0001", FullName = "Nguyễn Văn An", Phone = "0901234567", Address = "Hà Nội" },
            new Customer { CustomerId = "KH0002", FullName = "Trần Thị Bình", Phone = "0912345678", Email = "binh@example.com", Address = "Hải Phòng" },
            new Customer { CustomerId = "KH0003", FullName = "Lê Minh Châu", Phone = "0987654321", Address = "Đà Nẵng" });
    }

    private static Product P(string id, string name, ProductType type, string brandId, decimal price, int qty, string specs) =>
        new()
        {
            ProductId = id, Name = name, ProductType = type, BrandId = brandId,
            Price = price, Quantity = qty, Specs = specs, IsActive = true
        };
}
