using QuanLyCuaHang.DataAccess.Entities;
using QuanLyCuaHang.DataAccess.Utilities;

namespace QuanLyCuaHang.View;

/// <summary>Cột hiển thị trên DataGridView: tên thuộc tính, tiêu đề, định dạng.</summary>
internal sealed record GridColumn(string Name, string Header, string? Format = null, float Weight = 100);

/// <summary>Một lựa chọn trong ComboBox.</summary>
internal sealed record Choice<T>(T Value, string Text)
{
    public override string ToString() => Text;
}

internal static class FormActions
{
    /// <summary>
    /// Chạy thao tác bất đồng bộ: khóa form, hiện con trỏ chờ, bắt và hiển thị lỗi, mở khóa trong finally.
    /// </summary>
    public static async Task RunAsync(Form form, Func<Task> action)
    {
        if (!form.Enabled)
            return;
        var focused = form.ActiveControl;
        form.Enabled = false;
        form.UseWaitCursor = true;
        try
        {
            await action();
        }
        catch (EntityValidationException ex)
        {
            var messages = string.Join(Environment.NewLine, ex.Errors.Select(error => error.ErrorMessage));
            MessageBox.Show(form, messages, "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (DbErrors.IsBusy(ex))
        {
            MessageBox.Show(form, "Dữ liệu đang được máy khác sử dụng. Vui lòng thử lại.", "Hệ thống đang bận",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(form, ex.Message, "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(form, ex.GetBaseException().Message, "Lỗi hệ thống",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!form.IsDisposed)
            {
                form.UseWaitCursor = false;
                form.Enabled = true;
                // Khóa form làm mất focus, trả lại để dùng tiếp bàn phím.
                if (focused is { IsDisposed: false, CanFocus: true })
                    focused.Focus();
            }
        }
    }

    public static bool Confirm(Form form, string message) =>
        MessageBox.Show(form, message, form.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static void Info(Form form, string message) =>
        MessageBox.Show(form, message, form.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>Đổ dữ liệu vào lưới, chỉ hiện các cột được khai báo.</summary>
    public static void Bind<T>(DataGridView grid, IEnumerable<T> rows, params GridColumn[] columns)
    {
        grid.DataSource = rows.ToList();
        foreach (DataGridViewColumn column in grid.Columns)
            column.Visible = false;
        for (int i = 0; i < columns.Length; i++)
        {
            var spec = columns[i];
            var column = grid.Columns[spec.Name];
            if (column is null)
                continue;
            column.Visible = true;
            column.HeaderText = spec.Header;
            column.DisplayIndex = i;
            column.FillWeight = spec.Weight;
            if (spec.Format is not null)
            {
                column.DefaultCellStyle.Format = spec.Format;
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        // Ẩn cột làm mất dòng hiện hành dù dòng đầu vẫn tô xanh, nên phải chọn lại.
        if (grid.Rows.Count > 0 && grid.Columns.GetFirstColumn(DataGridViewElementStates.Visible) is { } first)
            grid.CurrentCell = grid.Rows[0].Cells[first.Index];
    }

    /// <summary>Lấy giá trị một ô của dòng đang chọn.</summary>
    public static T? SelectedValue<T>(DataGridView grid, string columnName) =>
        grid.CurrentRow?.Cells[columnName].Value is T value ? value : default;

    public static string Money(decimal value) => value.ToString("N0") + " ₫";

    public static string TypeText(ProductType type) => type switch
    {
        ProductType.DienThoai => "Điện thoại",
        ProductType.Laptop => "Laptop",
        _ => type.ToString()
    };

    public static Choice<ProductType>[] TypeChoices() =>
        Enum.GetValues<ProductType>().Select(t => new Choice<ProductType>(t, TypeText(t))).ToArray();
}
