namespace DoAn
{
    partial class frmMain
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.menuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDoiMatKhau = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQuanLy = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQL_ViTien = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQL_DanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.inBáoCáoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAdmin = new System.Windows.Forms.ToolStripMenuItem();
            this.menuBackup = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRestore = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabTongQuan = new System.Windows.Forms.TabPage();
            this.chartChiTieu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tabLichSu = new System.Windows.Forms.TabPage();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.cmbDanhMuc_Loc = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbLoai_Loc = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnXoaGiaoDich = new System.Windows.Forms.Button();
            this.btnLoc = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvGiaoDich = new System.Windows.Forms.DataGridView();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.btnThemKhoanThu = new System.Windows.Forms.Button();
            this.btnThemKhoanChi = new System.Windows.Forms.Button();
            this.lblSoDu = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbVi = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblXinChao = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.menuStripMain.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabTongQuan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartChiTieu)).BeginInit();
            this.tabLichSu.SuspendLayout();
            this.panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDich)).BeginInit();
            this.panelLeft.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripMain
            // 
            this.menuStripMain.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHeThong,
            this.menuQuanLy,
            this.menuAdmin});
            this.menuStripMain.Location = new System.Drawing.Point(0, 0);
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.Size = new System.Drawing.Size(1333, 28);
            this.menuStripMain.TabIndex = 0;
            this.menuStripMain.Text = "menuStrip1";
            // 
            // menuHeThong
            // 
            this.menuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDoiMatKhau,
            this.menuDangXuat});
            this.menuHeThong.Name = "menuHeThong";
            this.menuHeThong.Size = new System.Drawing.Size(85, 24);
            this.menuHeThong.Text = "Hệ thống";
            // 
            // menuDoiMatKhau
            // 
            this.menuDoiMatKhau.Name = "menuDoiMatKhau";
            this.menuDoiMatKhau.Size = new System.Drawing.Size(181, 26);
            this.menuDoiMatKhau.Text = "Đổi mật khẩu";
            this.menuDoiMatKhau.Click += new System.EventHandler(this.menuDoiMatKhau_Click);
            // 
            // menuDangXuat
            // 
            this.menuDangXuat.Name = "menuDangXuat";
            this.menuDangXuat.Size = new System.Drawing.Size(181, 26);
            this.menuDangXuat.Text = "Đăng xuất";
            this.menuDangXuat.Click += new System.EventHandler(this.menuDangXuat_Click);
            // 
            // menuQuanLy
            // 
            this.menuQuanLy.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuQL_ViTien,
            this.menuQL_DanhMuc,
            this.inBáoCáoToolStripMenuItem});
            this.menuQuanLy.Name = "menuQuanLy";
            this.menuQuanLy.Size = new System.Drawing.Size(73, 24);
            this.menuQuanLy.Text = "Quản lý";
            // 
            // menuQL_ViTien
            // 
            this.menuQL_ViTien.Name = "menuQL_ViTien";
            this.menuQL_ViTien.Size = new System.Drawing.Size(213, 26);
            this.menuQL_ViTien.Text = "Quản lý Ví tiền";
            this.menuQL_ViTien.Click += new System.EventHandler(this.menuQL_ViTien_Click);
            // 
            // menuQL_DanhMuc
            // 
            this.menuQL_DanhMuc.Name = "menuQL_DanhMuc";
            this.menuQL_DanhMuc.Size = new System.Drawing.Size(213, 26);
            this.menuQL_DanhMuc.Text = "Quản lý Danh mục";
            this.menuQL_DanhMuc.Click += new System.EventHandler(this.menuQL_DanhMuc_Click);
            // 
            // inBáoCáoToolStripMenuItem
            // 
            this.inBáoCáoToolStripMenuItem.Name = "inBáoCáoToolStripMenuItem";
            this.inBáoCáoToolStripMenuItem.Size = new System.Drawing.Size(213, 26);
            this.inBáoCáoToolStripMenuItem.Text = "In báo cáo";
            this.inBáoCáoToolStripMenuItem.Click += new System.EventHandler(this.inBáoCáoToolStripMenuItem_Click);
            // 
            // menuAdmin
            // 
            this.menuAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuBackup,
            this.menuRestore});
            this.menuAdmin.Name = "menuAdmin";
            this.menuAdmin.Size = new System.Drawing.Size(67, 24);
            this.menuAdmin.Text = "Admin";
            // 
            // menuBackup
            // 
            this.menuBackup.Name = "menuBackup";
            this.menuBackup.Size = new System.Drawing.Size(187, 26);
            this.menuBackup.Text = "Sao lưu CSDL";
            this.menuBackup.Click += new System.EventHandler(this.menuBackup_Click);
            // 
            // menuRestore
            // 
            this.menuRestore.Name = "menuRestore";
            this.menuRestore.Size = new System.Drawing.Size(187, 26);
            this.menuRestore.Text = "Phục hồi CSDL";
            this.menuRestore.Click += new System.EventHandler(this.menuRestore_Click);
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabTongQuan);
            this.tabControlMain.Controls.Add(this.tabLichSu);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControlMain.Location = new System.Drawing.Point(293, 28);
            this.tabControlMain.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1040, 685);
            this.tabControlMain.TabIndex = 1;
            // 
            // tabTongQuan
            // 
            this.tabTongQuan.BackColor = System.Drawing.Color.White;
            this.tabTongQuan.Controls.Add(this.chartChiTieu);
            this.tabTongQuan.Location = new System.Drawing.Point(4, 30);
            this.tabTongQuan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabTongQuan.Name = "tabTongQuan";
            this.tabTongQuan.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabTongQuan.Size = new System.Drawing.Size(1032, 651);
            this.tabTongQuan.TabIndex = 0;
            this.tabTongQuan.Text = "Tổng quan";
            // 
            // chartChiTieu
            // 
            chartArea1.Name = "ChartArea1";
            this.chartChiTieu.ChartAreas.Add(chartArea1);
            this.chartChiTieu.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartChiTieu.Legends.Add(legend1);
            this.chartChiTieu.Location = new System.Drawing.Point(4, 4);
            this.chartChiTieu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chartChiTieu.Name = "chartChiTieu";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Legend = "Legend1";
            series1.Name = "SeriesChiTieu";
            this.chartChiTieu.Series.Add(series1);
            this.chartChiTieu.Size = new System.Drawing.Size(1024, 643);
            this.chartChiTieu.TabIndex = 6;
            this.chartChiTieu.Text = "Biểu đồ chi tiêu";
            // 
            // tabLichSu
            // 
            this.tabLichSu.BackColor = System.Drawing.Color.White;
            this.tabLichSu.Controls.Add(this.panelFilter);
            this.tabLichSu.Controls.Add(this.dgvGiaoDich);
            this.tabLichSu.Location = new System.Drawing.Point(4, 30);
            this.tabLichSu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabLichSu.Name = "tabLichSu";
            this.tabLichSu.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabLichSu.Size = new System.Drawing.Size(1032, 648);
            this.tabLichSu.TabIndex = 1;
            this.tabLichSu.Text = "Lịch sử Giao dịch";
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelFilter.Controls.Add(this.cmbDanhMuc_Loc);
            this.panelFilter.Controls.Add(this.label6);
            this.panelFilter.Controls.Add(this.cmbLoai_Loc);
            this.panelFilter.Controls.Add(this.label5);
            this.panelFilter.Controls.Add(this.btnXoaGiaoDich);
            this.panelFilter.Controls.Add(this.btnLoc);
            this.panelFilter.Controls.Add(this.dtpDenNgay);
            this.panelFilter.Controls.Add(this.label4);
            this.panelFilter.Controls.Add(this.dtpTuNgay);
            this.panelFilter.Controls.Add(this.label3);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(4, 4);
            this.panelFilter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(1024, 92);
            this.panelFilter.TabIndex = 17;
            // 
            // cmbDanhMuc_Loc
            // 
            this.cmbDanhMuc_Loc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDanhMuc_Loc.FormattingEnabled = true;
            this.cmbDanhMuc_Loc.Location = new System.Drawing.Point(447, 12);
            this.cmbDanhMuc_Loc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbDanhMuc_Loc.Name = "cmbDanhMuc_Loc";
            this.cmbDanhMuc_Loc.Size = new System.Drawing.Size(265, 29);
            this.cmbDanhMuc_Loc.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(341, 16);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 23);
            this.label6.TabIndex = 9;
            this.label6.Text = "Danh mục:";
            // 
            // cmbLoai_Loc
            // 
            this.cmbLoai_Loc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoai_Loc.FormattingEnabled = true;
            this.cmbLoai_Loc.Location = new System.Drawing.Point(112, 12);
            this.cmbLoai_Loc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbLoai_Loc.Name = "cmbLoai_Loc";
            this.cmbLoai_Loc.Size = new System.Drawing.Size(199, 29);
            this.cmbLoai_Loc.TabIndex = 8;
            this.cmbLoai_Loc.SelectedIndexChanged += new System.EventHandler(this.cmbLoai_Loc_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 16);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 23);
            this.label5.TabIndex = 7;
            this.label5.Text = "Loại GD:";
            // 
            // btnXoaGiaoDich
            // 
            this.btnXoaGiaoDich.Location = new System.Drawing.Point(867, 49);
            this.btnXoaGiaoDich.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXoaGiaoDich.Name = "btnXoaGiaoDich";
            this.btnXoaGiaoDich.Size = new System.Drawing.Size(107, 31);
            this.btnXoaGiaoDich.TabIndex = 15;
            this.btnXoaGiaoDich.Text = "Xóa";
            this.btnXoaGiaoDich.UseVisualStyleBackColor = true;
            this.btnXoaGiaoDich.Click += new System.EventHandler(this.btnXoaGiaoDich_Click);
            // 
            // btnLoc
            // 
            this.btnLoc.Location = new System.Drawing.Point(752, 49);
            this.btnLoc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(107, 31);
            this.btnLoc.TabIndex = 14;
            this.btnLoc.Text = "Lọc";
            this.btnLoc.UseVisualStyleBackColor = true;
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(447, 50);
            this.dtpDenNgay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(159, 29);
            this.dtpDenNgay.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(341, 55);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 23);
            this.label4.TabIndex = 12;
            this.label4.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(112, 50);
            this.dtpTuNgay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(159, 29);
            this.dtpTuNgay.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 55);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 23);
            this.label3.TabIndex = 11;
            this.label3.Text = "Từ ngày:";
            // 
            // dgvGiaoDich
            // 
            this.dgvGiaoDich.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGiaoDich.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGiaoDich.Location = new System.Drawing.Point(4, 100);
            this.dgvGiaoDich.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvGiaoDich.Name = "dgvGiaoDich";
            this.dgvGiaoDich.RowHeadersWidth = 62;
            this.dgvGiaoDich.RowTemplate.Height = 28;
            this.dgvGiaoDich.Size = new System.Drawing.Size(1021, 542);
            this.dgvGiaoDich.TabIndex = 16;
            this.dgvGiaoDich.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGiaoDich_CellDoubleClick);
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.panelLeft.Controls.Add(this.btnThemKhoanThu);
            this.panelLeft.Controls.Add(this.btnThemKhoanChi);
            this.panelLeft.Controls.Add(this.lblSoDu);
            this.panelLeft.Controls.Add(this.label2);
            this.panelLeft.Controls.Add(this.cmbVi);
            this.panelLeft.Controls.Add(this.label1);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 28);
            this.panelLeft.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(293, 685);
            this.panelLeft.TabIndex = 3;
            // 
            // btnThemKhoanThu
            // 
            this.btnThemKhoanThu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(179)))), ((int)(((byte)(113)))));
            this.btnThemKhoanThu.FlatAppearance.BorderSize = 0;
            this.btnThemKhoanThu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemKhoanThu.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemKhoanThu.ForeColor = System.Drawing.Color.White;
            this.btnThemKhoanThu.Location = new System.Drawing.Point(21, 271);
            this.btnThemKhoanThu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnThemKhoanThu.Name = "btnThemKhoanThu";
            this.btnThemKhoanThu.Size = new System.Drawing.Size(253, 55);
            this.btnThemKhoanThu.TabIndex = 5;
            this.btnThemKhoanThu.Text = "+ THÊM KHOẢN THU";
            this.btnThemKhoanThu.UseVisualStyleBackColor = false;
            this.btnThemKhoanThu.Click += new System.EventHandler(this.btnThemKhoanThu_Click);
            // 
            // btnThemKhoanChi
            // 
            this.btnThemKhoanChi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(20)))), ((int)(((byte)(60)))));
            this.btnThemKhoanChi.FlatAppearance.BorderSize = 0;
            this.btnThemKhoanChi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemKhoanChi.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemKhoanChi.ForeColor = System.Drawing.Color.White;
            this.btnThemKhoanChi.Location = new System.Drawing.Point(21, 197);
            this.btnThemKhoanChi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnThemKhoanChi.Name = "btnThemKhoanChi";
            this.btnThemKhoanChi.Size = new System.Drawing.Size(253, 55);
            this.btnThemKhoanChi.TabIndex = 4;
            this.btnThemKhoanChi.Text = "- THÊM KHOẢN CHI";
            this.btnThemKhoanChi.UseVisualStyleBackColor = false;
            this.btnThemKhoanChi.Click += new System.EventHandler(this.btnThemKhoanChi_Click);
            // 
            // lblSoDu
            // 
            this.lblSoDu.AutoSize = true;
            this.lblSoDu.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoDu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.lblSoDu.Location = new System.Drawing.Point(15, 135);
            this.lblSoDu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSoDu.Name = "lblSoDu";
            this.lblSoDu.Size = new System.Drawing.Size(99, 37);
            this.lblSoDu.TabIndex = 3;
            this.lblSoDu.Text = "0 VND";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(16, 106);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Số Dư Hiện Tại:";
            // 
            // cmbVi
            // 
            this.cmbVi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVi.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbVi.FormattingEnabled = true;
            this.cmbVi.Location = new System.Drawing.Point(21, 57);
            this.cmbVi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbVi.Name = "cmbVi";
            this.cmbVi.Size = new System.Drawing.Size(252, 33);
            this.cmbVi.TabIndex = 1;
            this.cmbVi.SelectedIndexChanged += new System.EventHandler(this.cmbVi_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(16, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Chọn Ví:";
            // 
            // lblXinChao
            // 
            this.lblXinChao.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblXinChao.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblXinChao.Name = "lblXinChao";
            this.lblXinChao.Size = new System.Drawing.Size(214, 19);
            this.lblXinChao.Text = "Xin chào, [Tên Người Dùng]";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblXinChao});
            this.statusStrip1.Location = new System.Drawing.Point(0, 713);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1333, 25);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStripMain);
            this.MainMenuStrip = this.menuStripMain;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Chi tiêu Cá nhân";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabTongQuan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartChiTieu)).EndInit();
            this.tabLichSu.ResumeLayout(false);
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDich)).EndInit();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem menuHeThong;
        private System.Windows.Forms.ToolStripMenuItem menuDoiMatKhau;
        private System.Windows.Forms.ToolStripMenuItem menuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem menuQuanLy;
        private System.Windows.Forms.ToolStripMenuItem menuQL_ViTien;
        private System.Windows.Forms.ToolStripMenuItem menuQL_DanhMuc;
        private System.Windows.Forms.ToolStripMenuItem menuAdmin;
        private System.Windows.Forms.ToolStripMenuItem menuBackup;
        private System.Windows.Forms.ToolStripMenuItem menuRestore;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabTongQuan;
        private System.Windows.Forms.TabPage tabLichSu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbVi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblSoDu;
        private System.Windows.Forms.Button btnThemKhoanThu;
        private System.Windows.Forms.Button btnThemKhoanChi;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartChiTieu;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.DataGridView dgvGiaoDich;
        private System.Windows.Forms.Button btnXoaGiaoDich;
        private System.Windows.Forms.ToolStripMenuItem inBáoCáoToolStripMenuItem;
        private System.Windows.Forms.ComboBox cmbDanhMuc_Loc;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbLoai_Loc;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.ToolStripStatusLabel lblXinChao;
        private System.Windows.Forms.StatusStrip statusStrip1;
    }
}