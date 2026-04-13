using System;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DRBRubberMaterial.Data;
using DRBRubberMaterial.Model;
using System.Linq;
using System.Collections.Generic;

namespace DRBRubberMaterial.UI
{
    public partial class MaterialWeight : Form
    {
        private List<MaterialWeightViewModel> dataList = new List<MaterialWeightViewModel>();

        public MaterialWeight()
        {
            InitializeComponent();
            SetupGrid();
            LoadData();
        }

        private void MaterialWeight_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void SetupGrid()
        {
            gridView_MaterialWeight.OptionsBehavior.Editable = true;
            gridView_MaterialWeight.OptionsView.ShowGroupPanel = false;
            gridView_MaterialWeight.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView_MaterialWeight.OptionsView.ColumnAutoWidth = true;
            gridView_MaterialWeight.OptionsView.ShowIndicator = false;

            gridView_MaterialWeight.Columns.Clear();
            gridView_MaterialWeight.PopulateColumns(typeof(MaterialWeightViewModel));

            // Ẩn các cột không cần hiển thị
            foreach (GridColumn col in gridView_MaterialWeight.Columns.ToList())
            {
                if (col.FieldName == "Id" || col.FieldName == "MaterialId")
                {
                    col.Visible = false;
                }
            }

            // Cột STT
            GridColumn colSTT = gridView_MaterialWeight.Columns.AddField("STT");
            colSTT.Caption = "STT";
            colSTT.VisibleIndex = 0;
            colSTT.Width = 50;
            colSTT.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
            colSTT.OptionsColumn.AllowEdit = false;
            colSTT.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            // MaterialNo
            var colMaterialNo = gridView_MaterialWeight.Columns["MaterialNo"];
            if (colMaterialNo != null)
            {
                colMaterialNo.Caption = "Material No";
                colMaterialNo.VisibleIndex = 1;
                colMaterialNo.OptionsColumn.AllowEdit = false;
                colMaterialNo.OptionsColumn.ReadOnly = true;
            }

            // RecipeNo
            var colRecipeNo = gridView_MaterialWeight.Columns["RecipeNo"];
            if (colRecipeNo != null)
            {
                colRecipeNo.Caption = "Recipe No";
                colRecipeNo.VisibleIndex = 2;
                colRecipeNo.OptionsColumn.AllowEdit = false;
                colRecipeNo.OptionsColumn.ReadOnly = true;
            }

            var colWeightMachine1 = gridView_MaterialWeight.Columns["WeightMachine1"];
            if (colWeightMachine1 != null)
            {
                colWeightMachine1.Caption = "Máy #1-#2";
                colWeightMachine1.VisibleIndex = 3;
                colWeightMachine1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                colWeightMachine1.DisplayFormat.FormatString = "#,##0.##";
                colWeightMachine1.OptionsColumn.AllowEdit = true;
                SetupNumericColumn(colWeightMachine1);
            }

            var colWeightMachine2 = gridView_MaterialWeight.Columns["WeightMachine2"];
            if (colWeightMachine2 != null)
            {
                colWeightMachine2.Caption = "Máy #3";
                colWeightMachine2.VisibleIndex = 4;
                colWeightMachine2.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                colWeightMachine2.DisplayFormat.FormatString = "#,##0.##";
                colWeightMachine2.OptionsColumn.AllowEdit = true;
                SetupNumericColumn(colWeightMachine2);
            }

            var colWeightPerSheet = gridView_MaterialWeight.Columns["WeightPerSheet"];
            if (colWeightPerSheet != null)
            {
                colWeightPerSheet.Caption = "Trọng Lượng CST(Kg)";
                colWeightPerSheet.VisibleIndex = 5;
                colWeightPerSheet.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                colWeightPerSheet.DisplayFormat.FormatString = "#,##0.##";
                colWeightPerSheet.OptionsColumn.AllowEdit = true;
                SetupNumericColumn(colWeightPerSheet);
            }

            var colWeightRemixPerSheet = gridView_MaterialWeight.Columns["WeightRemixPerSheet"];
            if (colWeightRemixPerSheet != null)
            {
                colWeightRemixPerSheet.Caption = "Trọng Lượng CSTL (Kg)";
                colWeightRemixPerSheet.VisibleIndex = 6;
                colWeightRemixPerSheet.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                colWeightRemixPerSheet.DisplayFormat.FormatString = "#,##0.##";
                colWeightRemixPerSheet.OptionsColumn.AllowEdit = true;
                SetupNumericColumn(colWeightRemixPerSheet);
            }

            gridView_MaterialWeight.CustomUnboundColumnData += GridView_MaterialWeight_CustomUnboundColumnData;
            gridView_MaterialWeight.CellValueChanged += GridView_MaterialWeight_CellValueChanged;
            gridView_MaterialWeight.ApplyHeader();
        }

        private void SetupNumericColumn(GridColumn column)
        {
            var textEdit = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            textEdit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            textEdit.DisplayFormat.FormatString = "#,##0.##";
            textEdit.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            textEdit.EditFormat.FormatString = "#,##0.##";
            textEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            textEdit.Mask.EditMask = "#,##0.##";
            textEdit.Mask.UseMaskAsDisplayFormat = true;

            gridView_MaterialWeight.GridControl.RepositoryItems.Add(textEdit);
            column.ColumnEdit = textEdit;
        }

        private void GridView_MaterialWeight_CustomUnboundColumnData(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "STT" && e.IsGetData)
            {
                e.Value = e.ListSourceRowIndex + 1;
            }
        }

        private void GridView_MaterialWeight_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName != "WeightMachine1" &&
                e.Column.FieldName != "WeightMachine2" &&
                e.Column.FieldName != "WeightPerSheet" &&
                e.Column.FieldName != "WeightRemixPerSheet")   // ← Thêm điều kiện mới
                return;

            var view = sender as GridView;
            if (view == null) return;

            DialogResult result = MessageBox.Show(
                "Bạn có muốn thay đổi dữ liệu không?",
                "Xác nhận thay đổi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                view.RefreshRow(e.RowHandle);
                return;
            }

            int id = Convert.ToInt32(view.GetRowCellValue(e.RowHandle, "Id"));
            decimal? newValue = null;
            if (e.Value != null && decimal.TryParse(e.Value.ToString(), out decimal val))
                newValue = val;

            try
            {
                using var db = new AppDbContext();
                var entity = db.MaterialWeights.Find(id);
                if (entity != null)
                {
                    if (e.Column.FieldName == "WeightMachine1")
                        entity.WeightMachine1 = newValue;
                    else if (e.Column.FieldName == "WeightMachine2")
                        entity.WeightMachine2 = newValue;
                    else if (e.Column.FieldName == "WeightPerSheet")
                        entity.WeightPerSheet = newValue;
                    else if (e.Column.FieldName == "WeightRemixPerSheet")        // ← Xử lý cột mới
                        entity.WeightRemixPerSheet = newValue;

                    db.SaveChanges();
                    view.RefreshRow(e.RowHandle);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                view.RefreshRow(e.RowHandle);
            }
        }

        private void LoadData(string searchText = "")
        {
            gridView_MaterialWeight.BeginUpdate();
            try
            {
                using var db = new AppDbContext();
                var query = db.MaterialWeights
                              .AsNoTracking()
                              .Include(mw => mw.Material)
                              .OrderBy(mw => mw.MaterialNo)
                              .Select(mw => new MaterialWeightViewModel
                              {
                                  Id = mw.Id,
                                  MaterialId = mw.MaterialId,
                                  MaterialNo = mw.MaterialNo,
                                  RecipeNo = mw.RecipeNo,
                                  WeightMachine1 = mw.WeightMachine1,
                                  WeightMachine2 = mw.WeightMachine2,
                                  WeightPerSheet = mw.WeightPerSheet,
                                  WeightRemixPerSheet = mw.WeightRemixPerSheet     // ← Thêm vào Select
                              });

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    searchText = searchText.Trim().ToLower();
                    query = query.Where(mw =>
                        mw.MaterialNo.ToLower().Contains(searchText) ||
                        mw.RecipeNo.ToLower().Contains(searchText));
                }

                dataList = query.ToList();
                gridControl_MaterialWeight.DataSource = dataList;
                gridView_MaterialWeight.ClearSelection();
                gridView_MaterialWeight.FocusedRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                gridView_MaterialWeight.EndUpdate();
            }
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            LoadData(txt_search.Text);
        }

        private void btn_xuatexecl_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel File (*.xlsx)|*.xlsx";
                saveFileDialog.Title = "Xuất file Excel";
                saveFileDialog.FileName = "MaterialWeight.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    gridControl_MaterialWeight.ExportToXlsx(saveFileDialog.FileName);

                    MessageBox.Show("Xuất Excel thành công!",
                                    "Thông báo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    // Mở file sau khi xuất (tuỳ chọn)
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

    public class MaterialWeightViewModel
    {
        public int Id { get; set; }
        public int MaterialId { get; set; }
        public string MaterialNo { get; set; }
        public string RecipeNo { get; set; }
        public decimal? WeightMachine1 { get; set; }
        public decimal? WeightMachine2 { get; set; }
        public decimal? WeightPerSheet { get; set; }
        public decimal? WeightRemixPerSheet { get; set; }     // ← Đã thêm
    }
}