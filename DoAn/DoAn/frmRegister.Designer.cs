namespace DoAn
{
    partial class frmRegister
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnDangKy = new System.Windows.Forms.Button();
            this.txtXacNhanMatKhau_DK = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMatKhau_DK = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtEmail_DK = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTenDangNhap_DK = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtHoTen_DK = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.linkChuyenSangLogin = new System.Windows.Forms.LinkLabel();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDangKy
            // 
            this.btnDangKy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.btnDangKy.FlatAppearance.BorderSize = 0;
            this.btnDangKy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangKy.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangKy.ForeColor = System.Drawing.Color.White;
            this.btnDangKy.Location = new System.Drawing.Point(424, 450);
            this.btnDangKy.Name = "btnDangKy";
            this.btnDangKy.Size = new System.Drawing.Size(300, 50);
            this.btnDangKy.TabIndex = 6;
            this.btnDangKy.Text = "Tạo tài khoản";
            this.btnDangKy.UseVisualStyleBackColor = false;
            this.btnDangKy.Click += new System.EventHandler(this.btnDangKy_Click);
            // 
            // txtXacNhanMatKhau_DK
            // 
            this.txtXacNhanMatKhau_DK.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtXacNhanMatKhau_DK.Location = new System.Drawing.Point(424, 395);
            this.txtXacNhanMatKhau_DK.Name = "txtXacNhanMatKhau_DK";
            this.txtXacNhanMatKhau_DK.PasswordChar = '●';
            this.txtXacNhanMatKhau_DK.Size = new System.Drawing.Size(300, 29);
            this.txtXacNhanMatKhau_DK.TabIndex = 5;
            this.txtXacNhanMatKhau_DK.Validating += new System.ComponentModel.CancelEventHandler(this.txtXacNhanMatKhau_DK_Validating);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(420, 370);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(130, 19);
            this.label8.TabIndex = 8;
            this.label8.Text = "Xác nhận mật khẩu:";
            // 
            // txtMatKhau_DK
            // 
            this.txtMatKhau_DK.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMatKhau_DK.Location = new System.Drawing.Point(424, 325);
            this.txtMatKhau_DK.Name = "txtMatKhau_DK";
            this.txtMatKhau_DK.PasswordChar = '●';
            this.txtMatKhau_DK.Size = new System.Drawing.Size(300, 29);
            this.txtMatKhau_DK.TabIndex = 4;
            this.txtMatKhau_DK.Validating += new System.ComponentModel.CancelEventHandler(this.txtMatKhau_DK_Validating);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(420, 300);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 19);
            this.label7.TabIndex = 6;
            this.label7.Text = "Mật khẩu:";
            // 
            // txtEmail_DK
            // 
            this.txtEmail_DK.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail_DK.Location = new System.Drawing.Point(424, 255);
            this.txtEmail_DK.Name = "txtEmail_DK";
            this.txtEmail_DK.Size = new System.Drawing.Size(300, 29);
            this.txtEmail_DK.TabIndex = 3;
            this.txtEmail_DK.Validating += new System.ComponentModel.CancelEventHandler(this.txtEmail_DK_Validating);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(420, 230);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 19);
            this.label6.TabIndex = 4;
            this.label6.Text = "Email:";
            // 
            // txtTenDangNhap_DK
            // 
            this.txtTenDangNhap_DK.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenDangNhap_DK.Location = new System.Drawing.Point(424, 185);
            this.txtTenDangNhap_DK.Name = "txtTenDangNhap_DK";
            this.txtTenDangNhap_DK.Size = new System.Drawing.Size(300, 29);
            this.txtTenDangNhap_DK.TabIndex = 2;
            this.txtTenDangNhap_DK.Validating += new System.ComponentModel.CancelEventHandler(this.txtTenDangNhap_DK_Validating);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(420, 160);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 19);
            this.label5.TabIndex = 2;
            this.label5.Text = "Tên đăng nhập:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.label4.Location = new System.Drawing.Point(450, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(151, 41);
            this.label4.TabIndex = 1;
            this.label4.Text = "ĐĂNG KÝ";
            // 
            // txtHoTen_DK
            // 
            this.txtHoTen_DK.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHoTen_DK.Location = new System.Drawing.Point(424, 115);
            this.txtHoTen_DK.Name = "txtHoTen_DK";
            this.txtHoTen_DK.Size = new System.Drawing.Size(300, 29);
            this.txtHoTen_DK.TabIndex = 1;
            this.txtHoTen_DK.Validating += new System.ComponentModel.CancelEventHandler(this.txtHoTen_DK_Validating);
            this.txtHoTen_DK.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHoTen_DK_KeyPress);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(420, 90);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(73, 19);
            this.label9.TabIndex = 11;
            this.label9.Text = "Họ và Tên:";
            // 
            // linkChuyenSangLogin
            // 
            this.linkChuyenSangLogin.AutoSize = true;
            this.linkChuyenSangLogin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkChuyenSangLogin.Location = new System.Drawing.Point(490, 520);
            this.linkChuyenSangLogin.Name = "linkChuyenSangLogin";
            this.linkChuyenSangLogin.Size = new System.Drawing.Size(155, 15);
            this.linkChuyenSangLogin.TabIndex = 7;
            this.linkChuyenSangLogin.TabStop = true;
            this.linkChuyenSangLogin.Text = "Đã có tài khoản? Đăng nhập";
            this.linkChuyenSangLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkChuyenSangLogin_LinkClicked);
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.panelLeft.Controls.Add(this.labelWelcome);
            this.panelLeft.Controls.Add(this.pictureBoxLogo);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(350, 600);
            this.panelLeft.TabIndex = 8;
            // 
            // labelWelcome
            // 
            this.labelWelcome.AutoSize = true;
            this.labelWelcome.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWelcome.ForeColor = System.Drawing.Color.White;
            this.labelWelcome.Location = new System.Drawing.Point(65, 321);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(235, 30);
            this.labelWelcome.TabIndex = 1;
            this.labelWelcome.Text = "TẠO TÀI KHOẢN MỚI";
            this.labelWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Image = global::QuanLyChiTieuCaNhan.Properties.Resources.account;
            this.pictureBoxLogo.Location = new System.Drawing.Point(97, 150);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(150, 150);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 0;
            this.pictureBoxLogo.TabStop = false;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmRegister
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            // --- THÊM DÒNG NÀY ĐỂ KÍCH HOẠT VALIDATE TỰ ĐỘNG ---
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.linkChuyenSangLogin);
            this.Controls.Add(this.txtHoTen_DK);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnDangKy);
            this.Controls.Add(this.txtXacNhanMatKhau_DK);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtMatKhau_DK);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtEmail_DK);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtTenDangNhap_DK);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmRegister";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng ký tài khoản";
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Button btnDangKy;
        private System.Windows.Forms.TextBox txtXacNhanMatKhau_DK;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMatKhau_DK;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtEmail_DK;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTenDangNhap_DK;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtHoTen_DK;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.LinkLabel linkChuyenSangLogin;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}