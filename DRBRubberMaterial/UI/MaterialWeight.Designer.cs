namespace DRBRubberMaterial.UI
{
    partial class MaterialWeight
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaterialWeight));
            panel1 = new System.Windows.Forms.Panel();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            gridControl_MaterialWeight = new DevExpress.XtraGrid.GridControl();
            gridView_MaterialWeight = new DevExpress.XtraGrid.Views.Grid.GridView();
            panel2 = new System.Windows.Forms.Panel();
            button1 = new System.Windows.Forms.Button();
            txt_search = new System.Windows.Forms.TextBox();
            panel3 = new System.Windows.Forms.Panel();
            label1 = new System.Windows.Forms.Label();
            miniToolStrip = new System.Windows.Forms.ToolStrip();
            toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            toolStrip1 = new System.Windows.Forms.ToolStrip();
            btn_xuatexecl = new System.Windows.Forms.Button();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl_MaterialWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView_MaterialWeight).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1902, 1033);
            panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(gridControl_MaterialWeight, 0, 1);
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.8441429F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 83.15585F));
            tableLayoutPanel1.Size = new System.Drawing.Size(1902, 1033);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // gridControl_MaterialWeight
            // 
            gridControl_MaterialWeight.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControl_MaterialWeight.Location = new System.Drawing.Point(3, 177);
            gridControl_MaterialWeight.MainView = gridView_MaterialWeight;
            gridControl_MaterialWeight.Name = "gridControl_MaterialWeight";
            gridControl_MaterialWeight.Size = new System.Drawing.Size(1896, 853);
            gridControl_MaterialWeight.TabIndex = 0;
            gridControl_MaterialWeight.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView_MaterialWeight });
            // 
            // gridView_MaterialWeight
            // 
            gridView_MaterialWeight.GridControl = gridControl_MaterialWeight;
            gridView_MaterialWeight.Name = "gridView_MaterialWeight";
            gridView_MaterialWeight.OptionsView.ShowGroupPanel = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(btn_xuatexecl);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(txt_search);
            panel2.Controls.Add(panel3);
            panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            panel2.Location = new System.Drawing.Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(1896, 168);
            panel2.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = System.Drawing.Color.FromArgb(39, 185, 154);
            button1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            button1.Location = new System.Drawing.Point(377, 106);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(118, 49);
            button1.TabIndex = 2;
            button1.Text = "Tìm Kiếm";
            button1.UseVisualStyleBackColor = false;
            // 
            // txt_search
            // 
            txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txt_search.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txt_search.Location = new System.Drawing.Point(34, 118);
            txt_search.Name = "txt_search";
            txt_search.Size = new System.Drawing.Size(296, 30);
            txt_search.TabIndex = 1;
            txt_search.TextChanged += txt_search_TextChanged;
            // 
            // panel3
            // 
            panel3.BackColor = System.Drawing.Color.FromArgb(30, 42, 68);
            panel3.Controls.Add(label1);
            panel3.Dock = System.Windows.Forms.DockStyle.Top;
            panel3.Location = new System.Drawing.Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new System.Drawing.Size(1896, 93);
            panel3.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = System.Windows.Forms.DockStyle.Fill;
            label1.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            label1.Location = new System.Drawing.Point(0, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(1896, 93);
            label1.TabIndex = 1;
            label1.Text = "Danh Sách Trọng Lượng Cao Su Trộn Lại";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // miniToolStrip
            // 
            miniToolStrip.AccessibleName = "New item selection";
            miniToolStrip.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonDropDown;
            miniToolStrip.AutoSize = false;
            miniToolStrip.CanOverflow = false;
            miniToolStrip.Dock = System.Windows.Forms.DockStyle.None;
            miniToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            miniToolStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            miniToolStrip.Location = new System.Drawing.Point(0, 0);
            miniToolStrip.Name = "miniToolStrip";
            miniToolStrip.Size = new System.Drawing.Size(1896, 27);
            miniToolStrip.TabIndex = 1;
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            toolStripButton1.Image = (System.Drawing.Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new System.Drawing.Size(29, 24);
            toolStripButton1.Text = "toolStripButton1";
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripButton1 });
            toolStrip1.Location = new System.Drawing.Point(0, 101);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new System.Drawing.Size(1896, 27);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // btn_xuatexecl
            // 
            btn_xuatexecl.BackColor = System.Drawing.Color.FromArgb(2, 100, 17);
            btn_xuatexecl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btn_xuatexecl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            btn_xuatexecl.Location = new System.Drawing.Point(536, 106);
            btn_xuatexecl.Name = "btn_xuatexecl";
            btn_xuatexecl.Size = new System.Drawing.Size(118, 49);
            btn_xuatexecl.TabIndex = 3;
            btn_xuatexecl.Text = "Xuất Execl";
            btn_xuatexecl.UseVisualStyleBackColor = false;
            btn_xuatexecl.Click += btn_xuatexecl_Click;
            // 
            // MaterialWeight
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1902, 1033);
            Controls.Add(panel1);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "MaterialWeight";
            Text = "Trọng Lượng";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl_MaterialWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView_MaterialWeight).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private DevExpress.XtraGrid.GridControl gridControl_MaterialWeight;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView_MaterialWeight;
        private System.Windows.Forms.ToolStrip miniToolStrip;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btn_xuatexecl;
    }
}