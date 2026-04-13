namespace DRBRubberMaterial.UI
{
    partial class History
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(History));
            panel1 = new System.Windows.Forms.Panel();
            label1 = new System.Windows.Forms.Label();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            panel3 = new System.Windows.Forms.Panel();
            btn_search = new System.Windows.Forms.Button();
            date_end = new System.Windows.Forms.DateTimePicker();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            date_start = new System.Windows.Forms.DateTimePicker();
            panel2 = new System.Windows.Forms.Panel();
            gridControl_history = new DevExpress.XtraGrid.GridControl();
            bandedGridView_history = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridView();
            gridBand2 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            colMayDangSanXuat = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            colRecipeNoHangCanXuLy = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            colTrongLuong = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            colSoLuongTamTieuChuan = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            gridBand6 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            colRecipeNoHangDangSanXuat = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            colTrongLuongHangNguyen = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            colSoLuongTamCaoSuTron = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            gridBand4 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            bandedGridColumn9 = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            colTrongLuongCSTL = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            colSoLuongTamCaoSuTronLai = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            colContent = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            colTrongLuongThucTe = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            colTrangThai = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            gridBand1 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            btn_execl = new System.Windows.Forms.Button();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl_history).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bandedGridView_history).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.Color.FromArgb(30, 42, 68);
            panel1.Controls.Add(label1);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1902, 90);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = System.Windows.Forms.DockStyle.Fill;
            label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            label1.Location = new System.Drawing.Point(0, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(1902, 90);
            label1.TabIndex = 0;
            label1.Text = "Lịch Sử Cao Su Trộn Lại";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel3, 0, 0);
            tableLayoutPanel1.Controls.Add(panel2, 0, 1);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 90);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.1346769F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 88.8653259F));
            tableLayoutPanel1.Size = new System.Drawing.Size(1902, 943);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.Controls.Add(btn_execl);
            panel3.Controls.Add(btn_search);
            panel3.Controls.Add(date_end);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(date_start);
            panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            panel3.Location = new System.Drawing.Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new System.Drawing.Size(1896, 99);
            panel3.TabIndex = 1;
            // 
            // btn_search
            // 
            btn_search.AutoSize = true;
            btn_search.BackColor = System.Drawing.Color.FromArgb(39, 185, 154);
            btn_search.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btn_search.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            btn_search.Location = new System.Drawing.Point(815, 33);
            btn_search.Name = "btn_search";
            btn_search.Size = new System.Drawing.Size(119, 44);
            btn_search.TabIndex = 4;
            btn_search.Text = "Tìm Kiếm";
            btn_search.UseVisualStyleBackColor = false;
            btn_search.Click += btn_search_Click;
            // 
            // date_end
            // 
            date_end.CalendarFont = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            date_end.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            date_end.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            date_end.Location = new System.Drawing.Point(536, 40);
            date_end.Name = "date_end";
            date_end.Size = new System.Drawing.Size(247, 30);
            date_end.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label3.Location = new System.Drawing.Point(419, 44);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(101, 23);
            label3.TabIndex = 2;
            label3.Text = "Kết Thúc :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label2.Location = new System.Drawing.Point(32, 44);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(91, 23);
            label2.TabIndex = 1;
            label2.Text = "Bắt Đầu :";
            // 
            // date_start
            // 
            date_start.CalendarFont = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            date_start.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            date_start.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            date_start.Location = new System.Drawing.Point(139, 40);
            date_start.Name = "date_start";
            date_start.Size = new System.Drawing.Size(247, 30);
            date_start.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(gridControl_history);
            panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            panel2.Location = new System.Drawing.Point(3, 108);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(1896, 832);
            panel2.TabIndex = 0;
            // 
            // gridControl_history
            // 
            gridControl_history.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControl_history.Location = new System.Drawing.Point(0, 0);
            gridControl_history.MainView = bandedGridView_history;
            gridControl_history.Name = "gridControl_history";
            gridControl_history.Size = new System.Drawing.Size(1896, 832);
            gridControl_history.TabIndex = 0;
            gridControl_history.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { bandedGridView_history });
            // 
            // bandedGridView_history
            // 
            bandedGridView_history.Bands.AddRange(new DevExpress.XtraGrid.Views.BandedGrid.GridBand[] { gridBand2, gridBand6, gridBand4 });
            bandedGridView_history.Columns.AddRange(new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn[] { colTrongLuong, colSoLuongTamTieuChuan, colMayDangSanXuat, colRecipeNoHangCanXuLy, colContent, colRecipeNoHangDangSanXuat, colTrongLuongCSTL, colSoLuongTamCaoSuTron, bandedGridColumn9, colTrongLuongHangNguyen, colSoLuongTamCaoSuTronLai, colTrongLuongThucTe, colTrangThai });
            bandedGridView_history.GridControl = gridControl_history;
            bandedGridView_history.Name = "bandedGridView_history";
            bandedGridView_history.OptionsView.ShowGroupPanel = false;
            // 
            // gridBand2
            // 
            gridBand2.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gridBand2.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            gridBand2.AppearanceHeader.Options.UseFont = true;
            gridBand2.AppearanceHeader.Options.UseForeColor = true;
            gridBand2.AppearanceHeader.Options.UseTextOptions = true;
            gridBand2.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridBand2.Caption = "Cao su trộn tiêu chuẩn";
            gridBand2.Columns.Add(colMayDangSanXuat);
            gridBand2.Columns.Add(colRecipeNoHangCanXuLy);
            gridBand2.Columns.Add(colTrongLuong);
            gridBand2.Columns.Add(colSoLuongTamTieuChuan);
            gridBand2.Name = "gridBand2";
            gridBand2.RowCount = 2;
            gridBand2.VisibleIndex = 0;
            gridBand2.Width = 488;
            // 
            // colMayDangSanXuat
            // 
            colMayDangSanXuat.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            colMayDangSanXuat.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colMayDangSanXuat.AppearanceHeader.Options.UseFont = true;
            colMayDangSanXuat.AppearanceHeader.Options.UseForeColor = true;
            colMayDangSanXuat.AppearanceHeader.Options.UseTextOptions = true;
            colMayDangSanXuat.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colMayDangSanXuat.Caption = "Máy Banbury";
            colMayDangSanXuat.FieldName = "MayDangSanXuat";
            colMayDangSanXuat.MinWidth = 25;
            colMayDangSanXuat.Name = "colMayDangSanXuat";
            colMayDangSanXuat.Visible = true;
            colMayDangSanXuat.Width = 122;
            // 
            // colRecipeNoHangCanXuLy
            // 
            colRecipeNoHangCanXuLy.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            colRecipeNoHangCanXuLy.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colRecipeNoHangCanXuLy.AppearanceHeader.Options.UseFont = true;
            colRecipeNoHangCanXuLy.AppearanceHeader.Options.UseForeColor = true;
            colRecipeNoHangCanXuLy.AppearanceHeader.Options.UseTextOptions = true;
            colRecipeNoHangCanXuLy.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colRecipeNoHangCanXuLy.Caption = "Recipe No";
            colRecipeNoHangCanXuLy.FieldName = "RecipeNoHangCanXuLy";
            colRecipeNoHangCanXuLy.MinWidth = 25;
            colRecipeNoHangCanXuLy.Name = "colRecipeNoHangCanXuLy";
            colRecipeNoHangCanXuLy.Visible = true;
            colRecipeNoHangCanXuLy.Width = 105;
            // 
            // colTrongLuong
            // 
            colTrongLuong.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            colTrongLuong.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colTrongLuong.AppearanceHeader.Options.UseFont = true;
            colTrongLuong.AppearanceHeader.Options.UseForeColor = true;
            colTrongLuong.AppearanceHeader.Options.UseTextOptions = true;
            colTrongLuong.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colTrongLuong.Caption = "Khối lượng (kg)";
            colTrongLuong.FieldName = "TrongLuong";
            colTrongLuong.MinWidth = 25;
            colTrongLuong.Name = "colTrongLuong";
            colTrongLuong.Visible = true;
            colTrongLuong.Width = 170;
            // 
            // colSoLuongTamTieuChuan
            // 
            colSoLuongTamTieuChuan.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            colSoLuongTamTieuChuan.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colSoLuongTamTieuChuan.AppearanceHeader.Options.UseFont = true;
            colSoLuongTamTieuChuan.AppearanceHeader.Options.UseForeColor = true;
            colSoLuongTamTieuChuan.AppearanceHeader.Options.UseTextOptions = true;
            colSoLuongTamTieuChuan.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colSoLuongTamTieuChuan.Caption = "Số tấm";
            colSoLuongTamTieuChuan.FieldName = "SoLuongTamTieuChuan";
            colSoLuongTamTieuChuan.MinWidth = 25;
            colSoLuongTamTieuChuan.Name = "colSoLuongTamTieuChuan";
            colSoLuongTamTieuChuan.Visible = true;
            colSoLuongTamTieuChuan.Width = 91;
            // 
            // gridBand6
            // 
            gridBand6.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            gridBand6.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            gridBand6.AppearanceHeader.Options.UseFont = true;
            gridBand6.AppearanceHeader.Options.UseForeColor = true;
            gridBand6.AppearanceHeader.Options.UseTextOptions = true;
            gridBand6.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridBand6.Caption = "Lượng Sử Dụng Cao Su Trộn";
            gridBand6.Columns.Add(colRecipeNoHangDangSanXuat);
            gridBand6.Columns.Add(colTrongLuongHangNguyen);
            gridBand6.Columns.Add(colSoLuongTamCaoSuTron);
            gridBand6.Name = "gridBand6";
            gridBand6.VisibleIndex = 1;
            gridBand6.Width = 363;
            // 
            // colRecipeNoHangDangSanXuat
            // 
            colRecipeNoHangDangSanXuat.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            colRecipeNoHangDangSanXuat.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colRecipeNoHangDangSanXuat.AppearanceHeader.Options.UseFont = true;
            colRecipeNoHangDangSanXuat.AppearanceHeader.Options.UseForeColor = true;
            colRecipeNoHangDangSanXuat.AppearanceHeader.Options.UseTextOptions = true;
            colRecipeNoHangDangSanXuat.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colRecipeNoHangDangSanXuat.Caption = "Recipe No";
            colRecipeNoHangDangSanXuat.FieldName = "RecipeNoHangDangSanXuat";
            colRecipeNoHangDangSanXuat.MinWidth = 25;
            colRecipeNoHangDangSanXuat.Name = "colRecipeNoHangDangSanXuat";
            colRecipeNoHangDangSanXuat.Visible = true;
            colRecipeNoHangDangSanXuat.Width = 108;
            // 
            // colTrongLuongHangNguyen
            // 
            colTrongLuongHangNguyen.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            colTrongLuongHangNguyen.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colTrongLuongHangNguyen.AppearanceHeader.Options.UseFont = true;
            colTrongLuongHangNguyen.AppearanceHeader.Options.UseForeColor = true;
            colTrongLuongHangNguyen.AppearanceHeader.Options.UseTextOptions = true;
            colTrongLuongHangNguyen.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colTrongLuongHangNguyen.Caption = "Khối lượng (kg)";
            colTrongLuongHangNguyen.FieldName = "TrongLuongHangNguyen";
            colTrongLuongHangNguyen.MinWidth = 25;
            colTrongLuongHangNguyen.Name = "colTrongLuongHangNguyen";
            colTrongLuongHangNguyen.Visible = true;
            colTrongLuongHangNguyen.Width = 126;
            // 
            // colSoLuongTamCaoSuTron
            // 
            colSoLuongTamCaoSuTron.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            colSoLuongTamCaoSuTron.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colSoLuongTamCaoSuTron.AppearanceHeader.Options.UseFont = true;
            colSoLuongTamCaoSuTron.AppearanceHeader.Options.UseForeColor = true;
            colSoLuongTamCaoSuTron.AppearanceHeader.Options.UseTextOptions = true;
            colSoLuongTamCaoSuTron.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colSoLuongTamCaoSuTron.Caption = "Số Tấm";
            colSoLuongTamCaoSuTron.FieldName = "SoLuongTamCaoSuTron";
            colSoLuongTamCaoSuTron.MinWidth = 25;
            colSoLuongTamCaoSuTron.Name = "colSoLuongTamCaoSuTron";
            colSoLuongTamCaoSuTron.Visible = true;
            colSoLuongTamCaoSuTron.Width = 129;
            // 
            // gridBand4
            // 
            gridBand4.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            gridBand4.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            gridBand4.AppearanceHeader.Options.UseFont = true;
            gridBand4.AppearanceHeader.Options.UseForeColor = true;
            gridBand4.AppearanceHeader.Options.UseTextOptions = true;
            gridBand4.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridBand4.Caption = "Lượng Sử Dụng Cao Su Trộn Lại";
            gridBand4.Columns.Add(bandedGridColumn9);
            gridBand4.Columns.Add(colTrongLuongCSTL);
            gridBand4.Columns.Add(colSoLuongTamCaoSuTronLai);
            gridBand4.Columns.Add(colContent);
            gridBand4.Columns.Add(colTrongLuongThucTe);
            gridBand4.Columns.Add(colTrangThai);
            gridBand4.Name = "gridBand4";
            gridBand4.VisibleIndex = 2;
            gridBand4.Width = 948;
            // 
            // bandedGridColumn9
            // 
            bandedGridColumn9.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            bandedGridColumn9.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            bandedGridColumn9.AppearanceHeader.Options.UseFont = true;
            bandedGridColumn9.AppearanceHeader.Options.UseForeColor = true;
            bandedGridColumn9.AppearanceHeader.Options.UseTextOptions = true;
            bandedGridColumn9.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            bandedGridColumn9.Caption = "Recipe No";
            bandedGridColumn9.MinWidth = 25;
            bandedGridColumn9.Name = "bandedGridColumn9";
            bandedGridColumn9.Visible = true;
            bandedGridColumn9.Width = 108;
            // 
            // colTrongLuongCSTL
            // 
            colTrongLuongCSTL.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            colTrongLuongCSTL.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colTrongLuongCSTL.AppearanceHeader.Options.UseFont = true;
            colTrongLuongCSTL.AppearanceHeader.Options.UseForeColor = true;
            colTrongLuongCSTL.AppearanceHeader.Options.UseTextOptions = true;
            colTrongLuongCSTL.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colTrongLuongCSTL.Caption = "Khối lượng (kg)";
            colTrongLuongCSTL.FieldName = "TrongLuongCSTL";
            colTrongLuongCSTL.MinWidth = 25;
            colTrongLuongCSTL.Name = "colTrongLuongCSTL";
            colTrongLuongCSTL.Visible = true;
            colTrongLuongCSTL.Width = 132;
            // 
            // colSoLuongTamCaoSuTronLai
            // 
            colSoLuongTamCaoSuTronLai.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            colSoLuongTamCaoSuTronLai.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colSoLuongTamCaoSuTronLai.AppearanceHeader.Options.UseFont = true;
            colSoLuongTamCaoSuTronLai.AppearanceHeader.Options.UseForeColor = true;
            colSoLuongTamCaoSuTronLai.AppearanceHeader.Options.UseTextOptions = true;
            colSoLuongTamCaoSuTronLai.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colSoLuongTamCaoSuTronLai.Caption = "Số tấm";
            colSoLuongTamCaoSuTronLai.FieldName = "SoLuongTamCaoSuTronLai";
            colSoLuongTamCaoSuTronLai.MinWidth = 25;
            colSoLuongTamCaoSuTronLai.Name = "colSoLuongTamCaoSuTronLai";
            colSoLuongTamCaoSuTronLai.Visible = true;
            colSoLuongTamCaoSuTronLai.Width = 119;
            // 
            // colContent
            // 
            colContent.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            colContent.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colContent.AppearanceHeader.Options.UseFont = true;
            colContent.AppearanceHeader.Options.UseForeColor = true;
            colContent.AppearanceHeader.Options.UseTextOptions = true;
            colContent.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colContent.Caption = "Tỉ Lệ Sử Dụng Tiêu Chuẩn";
            colContent.FieldName = "Content";
            colContent.MinWidth = 25;
            colContent.Name = "colContent";
            colContent.Visible = true;
            colContent.Width = 203;
            // 
            // colTrongLuongThucTe
            // 
            colTrongLuongThucTe.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            colTrongLuongThucTe.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colTrongLuongThucTe.AppearanceHeader.Options.UseFont = true;
            colTrongLuongThucTe.AppearanceHeader.Options.UseForeColor = true;
            colTrongLuongThucTe.AppearanceHeader.Options.UseTextOptions = true;
            colTrongLuongThucTe.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colTrongLuongThucTe.Caption = "Khối Lượng Thực Tế CSTL(kg)";
            colTrongLuongThucTe.FieldName = "TrongLuongThucTe";
            colTrongLuongThucTe.MinWidth = 25;
            colTrongLuongThucTe.Name = "colTrongLuongThucTe";
            colTrongLuongThucTe.Visible = true;
            colTrongLuongThucTe.Width = 229;
            // 
            // colTrangThai
            // 
            colTrangThai.AppearanceHeader.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            colTrangThai.AppearanceHeader.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.ControlText;
            colTrangThai.AppearanceHeader.Options.UseFont = true;
            colTrangThai.AppearanceHeader.Options.UseForeColor = true;
            colTrangThai.AppearanceHeader.Options.UseTextOptions = true;
            colTrangThai.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colTrangThai.Caption = "Trạng Thái";
            colTrangThai.FieldName = "TrangThai";
            colTrangThai.MinWidth = 25;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.Visible = true;
            colTrangThai.Width = 157;
            // 
            // gridBand1
            // 
            gridBand1.Caption = "gridBand1";
            gridBand1.Name = "gridBand1";
            // 
            // btn_execl
            // 
            btn_execl.AutoSize = true;
            btn_execl.BackColor = System.Drawing.Color.FromArgb(2, 100, 17);
            btn_execl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btn_execl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            btn_execl.Location = new System.Drawing.Point(966, 33);
            btn_execl.Name = "btn_execl";
            btn_execl.Size = new System.Drawing.Size(119, 44);
            btn_execl.TabIndex = 5;
            btn_execl.Text = "Xuất Execl";
            btn_execl.UseVisualStyleBackColor = false;
            btn_execl.Click += btn_execl_Click;
            // 
            // History
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1902, 1033);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "History";
            Text = "Lịch Sử";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl_history).EndInit();
            ((System.ComponentModel.ISupportInitialize)bandedGridView_history).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand1;
        private DevExpress.XtraGrid.GridControl gridControl_history;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridView bandedGridView_history;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colMayDangSanXuat;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colRecipeNoHangCanXuLy;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colTrongLuong;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colSoLuongTamTieuChuan;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colRecipeNoHangDangSanXuat;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colTrongLuongHangNguyen;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colSoLuongTamCaoSuTron;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn bandedGridColumn9;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colTrongLuongCSTL;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colSoLuongTamCaoSuTronLai;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colContent;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colTrongLuongThucTe;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colTrangThai;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand2;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand6;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand4;
        private System.Windows.Forms.DateTimePicker date_end;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker date_start;
        private System.Windows.Forms.Button btn_search;
        private System.Windows.Forms.Button btn_execl;
    }
}