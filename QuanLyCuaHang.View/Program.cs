using Microsoft.Extensions.DependencyInjection;
using QuanLyCuaHang.Business;
using QuanLyCuaHang.Business.Implements;
using QuanLyCuaHang.DataAccess;
using QuanLyCuaHang.DataAccess.Implements;

namespace QuanLyCuaHang.View;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();

        // DbContext: Scoped, mỗi form con có một scope (và một DbContext) riêng.
        services.AddDbContext<StoreDbContext>();

        // ----- DataAccess -----
        services.AddScoped<IDataBaseDAO, DataBaseDAO>();
        services.AddScoped<IBrandDAO, BrandDAO>();
        services.AddScoped<IProductDAO, ProductDAO>();
        services.AddScoped<ICustomerDAO, CustomerDAO>();
        services.AddScoped<IInvoiceDAO, InvoiceDAO>();
        services.AddScoped<IInvoiceDetailDAO, InvoiceDetailDAO>();
        services.AddScoped<IImportReceiptDAO, ImportReceiptDAO>();
        services.AddScoped<IImportReceiptDetailDAO, ImportReceiptDetailDAO>();

        // ----- Business -----
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ISalesService, SalesService>();
        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddScoped<IImportService, ImportService>();

        // ----- View -----
        services.AddSingleton<IFormDialogs, ScopedFormDialogs>();
        services.AddTransient<frmChinh>();

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });
        using var mainScope = provider.CreateScope();
        Application.Run(mainScope.ServiceProvider.GetRequiredService<frmChinh>());
    }

    /// <summary>Mở form trong một scope DI riêng; scope và form được dispose khi đóng.</summary>
    private sealed class ScopedFormDialogs(IServiceScopeFactory scopes) : IFormDialogs
    {
        public TResult Show<TForm, TResult>(Func<TForm, TResult> show) where TForm : Form
        {
            using var scope = scopes.CreateScope();
            using var form = ActivatorUtilities.CreateInstance<TForm>(scope.ServiceProvider);
            return show(form);
        }
    }
}

/// <summary>Mở form con qua DI để form nhận service bằng constructor.</summary>
public interface IFormDialogs
{
    TResult Show<TForm, TResult>(Func<TForm, TResult> show) where TForm : Form;
}
