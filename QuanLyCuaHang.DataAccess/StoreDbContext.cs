using System.Configuration;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHang.DataAccess.Entities;

namespace QuanLyCuaHang.DataAccess;

/// <summary>
/// DbContext kết nối SQL Server qua EF Core, chuỗi kết nối đọc từ App.config của project View.
/// </summary>
public class StoreDbContext : DbContext
{
    public const string ConnectionStringName = "StoreDbConnection";

    public StoreDbContext()
    {
    }

    public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
    {
    }

    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceDetail> InvoiceDetails => Set<InvoiceDetail>();
    public DbSet<ImportReceipt> ImportReceipts => Set<ImportReceipt>();
    public DbSet<ImportReceiptDetail> ImportReceiptDetails => Set<ImportReceiptDetail>();

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        finally
        {
            // Mỗi DAO tự nạp lại dữ liệu cần sửa, không giữ trạng thái theo dõi giữa các lần lưu.
            ChangeTracker.Clear();
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(GetConnectionString());
    }

    private static string GetConnectionString()
    {
        string? connectionString = ConfigurationManager.ConnectionStrings[ConnectionStringName]?.ConnectionString;

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            // Khi chạy dotnet ef, cấu hình của tiến trình không phải là App.config của View.
            string[] candidateConfigPaths =
            {
                Path.Combine(AppContext.BaseDirectory, "QuanLyCuaHang.View.dll.config"),
                Path.Combine(AppContext.BaseDirectory, "App.config")
            };

            foreach (string configPath in candidateConfigPaths.Where(File.Exists))
            {
                var fileMap = new ExeConfigurationFileMap { ExeConfigFilename = configPath };
                var config = ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
                connectionString = config.ConnectionStrings.ConnectionStrings[ConnectionStringName]?.ConnectionString;
                if (!string.IsNullOrWhiteSpace(connectionString))
                    break;
            }
        }

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                $"Không tìm thấy chuỗi kết nối '{ConnectionStringName}' trong tệp App.config.");

        return connectionString;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Brand>().HasIndex(x => x.Name).IsUnique();

        modelBuilder.Entity<Product>(e =>
        {
            e.Property(x => x.ProductType).HasConversion<string>();
            e.Property(x => x.Price).HasPrecision(18, 0);
            e.ToTable(t => t.HasCheckConstraint("CK_Products_Quantity", "[Quantity] >= 0"));
            e.HasOne(x => x.Brand).WithMany(b => b.Products)
                .HasForeignKey(x => x.BrandId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>().HasIndex(x => x.Phone).IsUnique();

        modelBuilder.Entity<Invoice>(e =>
        {
            e.Property(x => x.TotalAmount).HasPrecision(18, 0);
            e.HasIndex(x => x.CreatedAt);
            e.HasOne(x => x.Customer).WithMany(c => c.Invoices)
                .HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InvoiceDetail>(e =>
        {
            e.HasKey(x => new { x.InvoiceId, x.ProductId });
            e.Property(x => x.UnitPrice).HasPrecision(18, 0);
            e.ToTable(t => t.HasCheckConstraint("CK_InvoiceDetails_Quantity", "[Quantity] > 0"));
            e.HasOne(x => x.Invoice).WithMany(i => i.Details)
                .HasForeignKey(x => x.InvoiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product).WithMany()
                .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ImportReceipt>().Property(x => x.TotalAmount).HasPrecision(18, 0);

        modelBuilder.Entity<ImportReceiptDetail>(e =>
        {
            e.HasKey(x => new { x.ReceiptId, x.ProductId });
            e.Property(x => x.UnitCost).HasPrecision(18, 0);
            e.ToTable(t => t.HasCheckConstraint("CK_ImportReceiptDetails_Quantity", "[Quantity] > 0"));
            e.HasOne(x => x.Receipt).WithMany(r => r.Details)
                .HasForeignKey(x => x.ReceiptId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product).WithMany()
                .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        SeedData.Apply(modelBuilder);
    }
}
