using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DRBRubberMaterial.Data;
using Microsoft.EntityFrameworkCore;
using DevExpress.XtraGrid.Views.BandedGrid;

namespace DRBRubberMaterial.UI
{
    public partial class History : Form
    {
        private readonly AppDbContext _context;

        public History()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadDataAsync();

            bandedGridView_history.OptionsBehavior.Editable = false;
            bandedGridView_history.OptionsSelection.EnableAppearanceFocusedRow = true;
            bandedGridView_history.OptionsView.ShowGroupPanel = false;
            bandedGridView_history.OptionsView.ShowIndicator = false;
            bandedGridView_history.CustomUnboundColumnData += bandedGridView_history_CustomUnboundColumnData;

            if (date_start != null)
                date_start.Value = DateTime.Today.AddDays(-30);

            if (date_end != null)
                date_end.Value = DateTime.Today;
        }

        private async Task LoadDataAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                var query = _context.MaterialHistories.AsNoTracking();

                if (startDate.HasValue)
                    query = query.Where(h => h.CreatedDate >= startDate.Value.Date);

                if (endDate.HasValue)
                    query = query.Where(h => h.CreatedDate < endDate.Value.Date.AddDays(1));

                var data = await query
                    .OrderByDescending(h => h.CreatedDate)
                    .ToListAsync();

                bandedGridView_history.BeginUpdate();
                try
                {
                    gridControl_history.DataSource = null;
                    gridControl_history.DataSource = data;

                    if (bandedGridView_history.Columns["STT"] == null)
                    {
                        var colSTT = bandedGridView_history.Columns.AddField("STT");
                        colSTT.Visible = true;
                        colSTT.VisibleIndex = 0;
                        colSTT.Caption = "STT";
                        colSTT.Width = 50;
                        colSTT.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
                    }

                    gridControl_history.RefreshDataSource();
                    bandedGridView_history.RefreshData();
                }
                finally
                {
                    bandedGridView_history.EndUpdate();
                }

                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bandedGridView_history_CustomUnboundColumnData(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "STT" && e.IsGetData)
            {
                e.Value = e.ListSourceRowIndex + 1;
            }
        }

        private void FormatGridColumns()
        {
            var view = bandedGridView_history;

            view.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            view.Appearance.Row.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            view.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            foreach (DevExpress.XtraGrid.Columns.GridColumn col in view.Columns)
            {
                if (col != null)
                {
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    col.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                    col.AppearanceCell.Options.UseTextOptions = true;
                    col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    col.AppearanceHeader.Options.UseTextOptions = true;
                }
            }

            string[] weightColumns = { "colTrongLuong", "colTrongLuongHangNguyen", "colTrongLuongCSTL", "colTrongLuongThucTe" };
            foreach (var colName in weightColumns)
            {
                var col = view.Columns[colName];
                if (col != null)
                {
                    col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    col.DisplayFormat.FormatString = "N2";
                }
            }

            var colCreatedDate = view.Columns["colCreatedDate"];
            if (colCreatedDate != null)
            {
                colCreatedDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                colCreatedDate.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            }

            var colContent = view.Columns["colContent"];
            if (colContent != null)
            {
                colContent.FieldName = "Content";
                colContent.Caption = "Tiêu Lệ Sử Dụng Tiêu Chuẩn";
                colContent.Visible = true;
                colContent.VisibleIndex = 6;
                colContent.Width = 220;
                colContent.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                colContent.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                colContent.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                colContent.AppearanceCell.Options.UseTextOptions = true;
                colContent.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                colContent.AppearanceHeader.Options.UseTextOptions = true;
            }
        }

        private async void History_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async void btn_search_Click(object sender, EventArgs e)
        {
            if (date_start == null || date_end == null)
            {
                MessageBox.Show("Vui lòng chọn ngày bắt đầu và ngày kết thúc!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime start = date_start.Value.Date;
            DateTime end = date_end.Value.Date;

            if (start > end)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadDataAsync(start, end);
        }

        public async Task RefreshData()
        {
            await LoadDataAsync();
        }

        private void btn_execl_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel File (*.xlsx)|*.xlsx";
                saveFileDialog.Title = "Xuất file Excel";
                saveFileDialog.FileName = "History.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    bandedGridView_history.OptionsPrint.AutoWidth = false;
                    bandedGridView_history.BestFitColumns();

                    var options = new DevExpress.XtraPrinting.XlsxExportOptionsEx();
                    options.ExportType = DevExpress.Export.ExportType.WYSIWYG; // giữ nguyên giao diện grid

                    gridControl_history.ExportToXlsx(saveFileDialog.FileName, options);

                    MessageBox.Show("Xuất Excel thành công!",
                                    "Thông báo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    // Mở file
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = saveFileDialog.FileName,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message,
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

    }
}