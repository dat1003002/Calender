using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using DRBRubberMaterial.Data;
using DRBRubberMaterial.Model;

namespace DRBRubberMaterial.UI
{
    public partial class Material : Form
    {
        private int? editingId = null;

        public Material()
        {
            InitializeComponent();
            SetupGrid();
            LoadData();
        }

        private void Material_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void SetupGrid()
        {
            gridView_material.OptionsView.ShowGroupPanel = false;
            gridView_material.OptionsBehavior.Editable = false;
            gridView_material.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView_material.OptionsView.ColumnAutoWidth = true;
            gridView_material.OptionsView.ShowIndicator = false;

            gridView_material.Columns.Clear();
            gridView_material.PopulateColumns(typeof(DRBRubberMaterial.Model.Material));

            // Ẩn tất cả các cột liên quan đến Weight
            foreach (GridColumn col in gridView_material.Columns.ToList())
            {
                if (col.FieldName != null &&
                    (col.FieldName.StartsWith("Weight") ||
                     col.FieldName.Contains(".Weight") ||
                     col.FieldName == "Weight"))
                {
                    col.Visible = false;
                    col.VisibleIndex = -1;
                }
            }

            var colId = gridView_material.Columns["Id"];
            if (colId != null)
            {
                colId.Visible = false;
                colId.VisibleIndex = -1;
            }

            GridColumn colSTT = gridView_material.Columns.AddField("STT");
            colSTT.Caption = "STT";
            colSTT.VisibleIndex = 0;
            colSTT.Width = 50;
            colSTT.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
            colSTT.OptionsColumn.AllowEdit = false;
            colSTT.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            var colMaterialNo = gridView_material.Columns["MaterialNo"];
            if (colMaterialNo != null)
            {
                colMaterialNo.Caption = "Material No";
                colMaterialNo.VisibleIndex = 1;
            }

            var colRecipeNo = gridView_material.Columns["RecipeNo"];
            if (colRecipeNo != null)
            {
                colRecipeNo.Caption = "RecipeNo";
                colRecipeNo.VisibleIndex = 2;
            }

            var colCompoundInfo = gridView_material.Columns["CompoundInfo"];
            if (colCompoundInfo != null)
            {
                colCompoundInfo.Caption = "CompoundInfo";
                colCompoundInfo.VisibleIndex = 3;
                colCompoundInfo.Width = 250;
                colCompoundInfo.MinWidth = 200;
            }

            ConfigurePercentColumn("Percent1", "1st");
            ConfigurePercentColumn("Percent2", "2nd");
            ConfigurePercentColumn("Percent3", "3rd");
            ConfigurePercentColumn("Percent4", "4th");
            ConfigurePercentColumn("Percent5", "5th");

            ConfigureContentColumn("Content1", "Content");
            ConfigureContentColumn("Content2", "Content");
            ConfigureContentColumn("Content3", "Content");
            ConfigureContentColumn("Content4", "Content");
            ConfigureContentColumn("Content5", "Content");

            gridView_material.CustomUnboundColumnData += GridView_material_CustomUnboundColumnData;
            gridView_material.FocusedRowChanged += GridView_material_FocusedRowChanged;
            gridView_material.ApplyHeader();
        }

        private void GridView_material_CustomUnboundColumnData(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "STT" && e.IsGetData)
            {
                e.Value = e.ListSourceRowIndex + 1;
            }
        }

        private void ConfigurePercentColumn(string fieldName, string caption)
        {
            var column = gridView_material.Columns[fieldName];
            if (column != null)
            {
                column.Caption = caption;
                column.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                column.DisplayFormat.FormatString = "n0";
            }
        }

        private void ConfigureContentColumn(string fieldName, string caption)
        {
            var column = gridView_material.Columns[fieldName];
            if (column != null)
            {
                column.Caption = caption;
                column.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                column.DisplayFormat.FormatString = "{0:n0} %";
            }
        }

        private void GridView_material_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (e.FocusedRowHandle < 0) return;

            var row = gridView_material.GetFocusedRow();
            if (row == null) return;

            dynamic dataRow = row;
            editingId = dataRow.Id;

            txt_MaterialNo.Text = dataRow.MaterialNo?.ToString() ?? "";
            txt_RecipeNo.Text = dataRow.RecipeNo?.ToString() ?? "";
            txt_CompoundInfo.Text = dataRow.CompoundInfo?.ToString() ?? "";
            txt_Percent1.Text = dataRow.Percent1?.ToString() ?? "";
            txt_Content1.Text = dataRow.Content1?.ToString("n0") ?? "";
            txt_Percent2.Text = dataRow.Percent2?.ToString() ?? "";
            txt_Content2.Text = dataRow.Content2?.ToString("n0") ?? "";
            txt_Percent3.Text = dataRow.Percent3?.ToString() ?? "";
            txt_Content3.Text = dataRow.Content3?.ToString("n0") ?? "";
            txt_Percent4.Text = dataRow.Percent4?.ToString() ?? "";
            txt_Content4.Text = dataRow.Content4?.ToString("n0") ?? "";
            txt_Percent5.Text = dataRow.Percent5?.ToString() ?? "";
            txt_Content5.Text = dataRow.Content5?.ToString("n0") ?? "";
        }

        private void LoadData()
        {
            gridView_material.BeginUpdate();
            try
            {
                using var db = new AppDbContext();
                var data = db.Materials
                             .AsNoTracking()
                             .Include(m => m.Weight)
                             .OrderBy(m => m.MaterialNo)
                             .Select(m => new
                             {
                                 m.Id,
                                 m.MaterialNo,
                                 m.RecipeNo,
                                 m.CompoundInfo,
                                 m.Percent1,
                                 m.Content1,
                                 m.Percent2,
                                 m.Content2,
                                 m.Percent3,
                                 m.Content3,
                                 m.Percent4,
                                 m.Content4,
                                 m.Percent5,
                                 m.Content5
                             })
                             .ToList();

                gridControl_material.DataSource = data;
                gridView_material.ClearSelection();
                gridView_material.FocusedRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle;
                editingId = null;
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                gridView_material.EndUpdate();
            }
        }

        private void btn_addMaterial_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MaterialNo.Text))
            {
                MessageBox.Show("Vui lòng nhập Material No.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_MaterialNo.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_RecipeNo.Text))
            {
                MessageBox.Show("Vui lòng nhập Recipe No.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_RecipeNo.Focus();
                return;
            }

            string SafeText(string input) => string.IsNullOrWhiteSpace(input) ? null : input.Trim();
            decimal? ParsePercent(string input)
            {
                if (string.IsNullOrWhiteSpace(input)) return null;
                string cleaned = input.Trim().Replace("%", "").Replace(",", ".").Trim();
                if (decimal.TryParse(cleaned, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal result))
                    return result;
                return null;
            }

            try
            {
                using var db = new AppDbContext();
                if (db.Materials.Any(m => m.MaterialNo == txt_MaterialNo.Text.Trim()))
                {
                    MessageBox.Show("Material No này đã tồn tại. Vui lòng nhập mã khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_MaterialNo.Focus();
                    return;
                }

                var newMaterial = new Model.Material
                {
                    MaterialNo = txt_MaterialNo.Text.Trim(),
                    RecipeNo = txt_RecipeNo.Text.Trim(),
                    CompoundInfo = SafeText(txt_CompoundInfo.Text),
                    Percent1 = SafeText(txt_Percent1.Text),
                    Content1 = ParsePercent(txt_Content1.Text),
                    Percent2 = SafeText(txt_Percent2.Text),
                    Content2 = ParsePercent(txt_Content2.Text),
                    Percent3 = SafeText(txt_Percent3.Text),
                    Content3 = ParsePercent(txt_Content3.Text),
                    Percent4 = SafeText(txt_Percent4.Text),
                    Content4 = ParsePercent(txt_Content4.Text),
                    Percent5 = SafeText(txt_Percent5.Text),
                    Content5 = ParsePercent(txt_Content5.Text)
                };

                using var transaction = db.Database.BeginTransaction();
                db.Materials.Add(newMaterial);
                db.SaveChanges();

                var newWeight = new Model.MaterialWeight
                {
                    MaterialId = newMaterial.Id,
                    MaterialNo = newMaterial.MaterialNo,
                    RecipeNo = newMaterial.RecipeNo,
                    WeightMachine1 = 0,
                    WeightMachine2 = 0
                };

                db.MaterialWeights.Add(newWeight);
                db.SaveChanges();
                transaction.Commit();

                MessageBox.Show("Thêm mới Material thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm Material: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_editMaterial_Click(object sender, EventArgs e)
        {
            if (editingId == null)
            {
                MessageBox.Show("Vui lòng chọn một Material để chỉnh sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_MaterialNo.Text) || string.IsNullOrWhiteSpace(txt_RecipeNo.Text))
            {
                MessageBox.Show("Material No và Recipe No không được để trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new AppDbContext();
                using var transaction = db.Database.BeginTransaction();

                var material = db.Materials
                                 .Include(m => m.Weight)
                                 .FirstOrDefault(m => m.Id == editingId.Value);

                if (material == null)
                {
                    MessageBox.Show("Không tìm thấy Material.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string newMaterialNo = txt_MaterialNo.Text.Trim();
                string newRecipeNo = txt_RecipeNo.Text.Trim();

                if (db.Materials.Any(m => m.MaterialNo == newMaterialNo && m.Id != editingId.Value))
                {
                    MessageBox.Show("Material No này đã tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_MaterialNo.Focus();
                    return;
                }

                material.MaterialNo = newMaterialNo;
                material.RecipeNo = newRecipeNo;
                material.CompoundInfo = string.IsNullOrWhiteSpace(txt_CompoundInfo.Text) ? null : txt_CompoundInfo.Text.Trim();

                material.Percent1 = string.IsNullOrWhiteSpace(txt_Percent1.Text) ? null : txt_Percent1.Text.Trim();
                material.Content1 = ParsePercent(txt_Content1.Text);
                material.Percent2 = string.IsNullOrWhiteSpace(txt_Percent2.Text) ? null : txt_Percent2.Text.Trim();
                material.Content2 = ParsePercent(txt_Content2.Text);
                material.Percent3 = string.IsNullOrWhiteSpace(txt_Percent3.Text) ? null : txt_Percent3.Text.Trim();
                material.Content3 = ParsePercent(txt_Content3.Text);
                material.Percent4 = string.IsNullOrWhiteSpace(txt_Percent4.Text) ? null : txt_Percent4.Text.Trim();
                material.Content4 = ParsePercent(txt_Content4.Text);
                material.Percent5 = string.IsNullOrWhiteSpace(txt_Percent5.Text) ? null : txt_Percent5.Text.Trim();
                material.Content5 = ParsePercent(txt_Content5.Text);

                if (material.Weight != null)
                {
                    material.Weight.MaterialNo = newMaterialNo;
                    material.Weight.RecipeNo = newRecipeNo;
                }

                db.SaveChanges();
                transaction.Commit();

                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btn_deleteMaterial_Click(object sender, EventArgs e)
        {
            if (editingId == null)
            {
                MessageBox.Show("Vui lòng chọn một Material từ bảng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa Material này không?\n\nHành động này không thể hoàn tác.",
                                                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult != DialogResult.Yes) return;

            try
            {
                using var db = new AppDbContext();
                using var transaction = db.Database.BeginTransaction();

                var materialToDelete = db.Materials
                                        .Include(m => m.Weight)
                                        .FirstOrDefault(m => m.Id == editingId.Value);

                if (materialToDelete == null)
                {
                    MessageBox.Show("Không tìm thấy Material cần xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                db.Materials.Remove(materialToDelete);
                db.SaveChanges();
                transaction.Commit();

                MessageBox.Show("Xóa Material thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa Material: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_execl_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Excel Files|*.xlsx;*.xls";
            openFileDialog.Title = "Chọn file Excel để import Material";

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            string filePath = openFileDialog.FileName;

            try
            {
                ExcelPackage.License.SetNonCommercialPersonal("DRBRubberMaterial");

                using var package = new ExcelPackage(new FileInfo(filePath));
                var worksheet = package.Workbook.Worksheets[0];

                if (worksheet == null || worksheet.Dimension == null)
                {
                    MessageBox.Show("File Excel không có dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int rowCount = worksheet.Dimension.Rows;
                if (rowCount < 2)
                {
                    MessageBox.Show("File Excel không có dữ liệu hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var db = new AppDbContext();
                using var transaction = db.Database.BeginTransaction();

                int successCount = 0;
                int duplicateCount = 0;
                List<string> duplicateList = new List<string>();

                for (int row = 2; row <= rowCount; row++)
                {
                    try
                    {
                        string materialNo = worksheet.Cells[row, 1].Text?.Trim();
                        string recipeNo = worksheet.Cells[row, 2].Text?.Trim();
                        string compoundInfo = worksheet.Cells[row, 3].Text?.Trim();

                        string percent1 = worksheet.Cells[row, 4].Text?.Trim();
                        decimal? content1 = ParsePercent(worksheet.Cells[row, 5].Text);
                        string percent2 = worksheet.Cells[row, 6].Text?.Trim();
                        decimal? content2 = ParsePercent(worksheet.Cells[row, 7].Text);
                        string percent3 = worksheet.Cells[row, 8].Text?.Trim();
                        decimal? content3 = ParsePercent(worksheet.Cells[row, 9].Text);
                        string percent4 = worksheet.Cells[row, 10].Text?.Trim();
                        decimal? content4 = ParsePercent(worksheet.Cells[row, 11].Text);
                        string percent5 = worksheet.Cells[row, 12].Text?.Trim();
                        decimal? content5 = ParsePercent(worksheet.Cells[row, 13].Text);

                        if (string.IsNullOrWhiteSpace(materialNo) || string.IsNullOrWhiteSpace(recipeNo))
                        {
                            continue;
                        }

                        if (db.Materials.Any(m => m.MaterialNo == materialNo))
                        {
                            duplicateList.Add(materialNo);
                            duplicateCount++;
                            continue;
                        }

                        var newMaterial = new Model.Material
                        {
                            MaterialNo = materialNo,
                            RecipeNo = recipeNo,
                            CompoundInfo = string.IsNullOrWhiteSpace(compoundInfo) ? null : compoundInfo,
                            Percent1 = percent1,
                            Content1 = content1,
                            Percent2 = percent2,
                            Content2 = content2,
                            Percent3 = percent3,
                            Content3 = content3,
                            Percent4 = percent4,
                            Content4 = content4,
                            Percent5 = percent5,
                            Content5 = content5
                        };

                        db.Materials.Add(newMaterial);
                        db.SaveChanges();

                        var newWeight = new Model.MaterialWeight
                        {
                            MaterialId = newMaterial.Id,
                            MaterialNo = newMaterial.MaterialNo,
                            RecipeNo = newMaterial.RecipeNo,
                            WeightMachine1 = 0,
                            WeightMachine2 = 0
                        };

                        db.MaterialWeights.Add(newWeight);
                        db.SaveChanges();

                        successCount++;
                    }
                    catch
                    {
                    }
                }

                transaction.Commit();

                string message = $"Import hoàn tất!\n\nThành công: {successCount} bản ghi";
                if (duplicateCount > 0)
                {
                    message += $"\n\nTrùng lặp (đã bỏ qua): {duplicateCount} bản ghi\n";
                    message += "Các MaterialNo bị trùng:\n";
                    message += string.Join("\n", duplicateList);
                }

                MessageBox.Show(message, "Kết quả Import", MessageBoxButtons.OK,
                    duplicateCount > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                if (successCount > 0)
                {
                    LoadData();
                    ClearInputFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi import file Excel:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal? ParsePercent(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;

            string cleaned = input.Trim()
                                 .Replace("%", "")
                                 .Replace(" ", "")
                                 .Replace(",", ".").Trim();

            if (decimal.TryParse(cleaned, System.Globalization.NumberStyles.Any,
                                 System.Globalization.CultureInfo.InvariantCulture, out decimal result))
            {
                return result;
            }
            return null;
        }

        private void ClearInputFields()
        {
            editingId = null;
            txt_MaterialNo.Clear();
            txt_RecipeNo.Clear();
            txt_CompoundInfo.Clear();
            txt_Percent1.Clear();
            txt_Content1.Clear();
            txt_Percent2.Clear();
            txt_Content2.Clear();
            txt_Percent3.Clear();
            txt_Content3.Clear();
            txt_Percent4.Clear();
            txt_Content4.Clear();
            txt_Percent5.Clear();
            txt_Content5.Clear();
        }

        private void btn_soluong_Click(object sender, EventArgs e)
        {
            MaterialWeight frmMaterialWeight = new MaterialWeight();
            frmMaterialWeight.ShowDialog();
        }
    }
}