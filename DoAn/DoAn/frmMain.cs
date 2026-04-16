using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;

namespace DoAn
{
    public partial class frmMain : Form
    {
        string connectionString =
            "Server=CandyK\\SQLLLL;Database=QuanLyThuChiWinforms;User Id=sa;Password=123;TrustServerCertificate=True;";
        public frmMain()
        {
            InitializeComponent();
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            // Bước 1: Hiển thị thông tin người dùng từ UserSession (đã tạo)
            lblXinChao.Text = $"Xin chào, {UserSession.HoTen}";

            // Bước 2: Xử lý Phân quyền
            if (UserSession.VaiTro != "Admin")
            {
                // Nếu không phải Admin, ẩn toàn bộ menu Admin đi
                menuAdmin.Visible = false;
            }
            cmbLoai_Loc.Items.Add("Tất cả");
            cmbLoai_Loc.Items.Add("Thu");
            cmbLoai_Loc.Items.Add("Chi");
            cmbLoai_Loc.SelectedIndex = 0; // Chọn "Tất cả"

            // Tải bộ lọc "Danh mục" 
            LoadDanhMucLocComboBox();
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            // Set ngày "Đến" là ngày hôm nay
            dtpDenNgay.Value = DateTime.Now;

            // Bước 3: Tải dữ liệu ban đầu
            LoadViTienComboBox();

            

            dtpTuNgay.MaxDate = DateTime.Now;
            dtpDenNgay.MaxDate = DateTime.Now;
        }


        private void LoadViTienComboBox()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Chỉ tải ví của người dùng đang đăng nhập
                    string query = "SELECT WalletID, TenVi FROM ViTien WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            

                            cmbVi.DisplayMember = "TenVi";  // Hiển thị TenVi
                            cmbVi.ValueMember = "WalletID"; // Lấy giá trị là WalletID


                            cmbVi.DataSource = dt;
                        }
                        else
                        {
                            // Nếu người dùng chưa có ví nào
                            lblSoDu.Text = "Bạn chưa có ví";
                            // Cũng nên xóa dữ liệu cũ (nếu có)
                            dgvGiaoDich.DataSource = null;
                            chartChiTieu.Series["SeriesChiTieu"].Points.Clear();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách ví: " + ex.Message);
            }
        }
        private void LoadSoDuHienTai(int walletID)
        {
            // Tính toán số dư
            decimal soDu = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Tạo một Stored Procedure để tính toán
                   

                    // 1. Lấy số dư ban đầu
                    string querySoDuBanDau = "SELECT SoDuBanDau FROM ViTien WHERE WalletID = @WalletID";
                    decimal soDuBanDau = 0;
                    using (SqlCommand cmd = new SqlCommand(querySoDuBanDau, conn))
                    {
                        cmd.Parameters.AddWithValue("@WalletID", walletID);
                        var result = cmd.ExecuteScalar();
                        if (result != DBNull.Value) soDuBanDau = Convert.ToDecimal(result);
                    }

                    // 2. Tính tổng Thu
                    string queryThu = @"SELECT ISNULL(SUM(g.SoTien), 0) 
                                      FROM GiaoDich g
                                      JOIN DanhMuc d ON g.CategoryID = d.CategoryID
                                      WHERE g.WalletID = @WalletID AND d.LoaiDanhMuc = N'Thu'";
                    decimal tongThu = 0;
                    using (SqlCommand cmd = new SqlCommand(queryThu, conn))
                    {
                        cmd.Parameters.AddWithValue("@WalletID", walletID);
                        tongThu = Convert.ToDecimal(cmd.ExecuteScalar());
                    }

                    // 3. Tính tổng Chi
                    string queryChi = @"SELECT ISNULL(SUM(g.SoTien), 0) 
                                      FROM GiaoDich g
                                      JOIN DanhMuc d ON g.CategoryID = d.CategoryID
                                      WHERE g.WalletID = @WalletID AND d.LoaiDanhMuc = N'Chi'";
                    decimal tongChi = 0;
                    using (SqlCommand cmd = new SqlCommand(queryChi, conn))
                    {
                        cmd.Parameters.AddWithValue("@WalletID", walletID);
                        tongChi = Convert.ToDecimal(cmd.ExecuteScalar());
                    }

                    // 4. Tính số dư cuối cùng
                    soDu = soDuBanDau + tongThu - tongChi;

                    // Định dạng tiền tệ VND
                    CultureInfo culture = new CultureInfo("vi-VN");
                    lblSoDu.Text = soDu.ToString("C0", culture); // C0: 0 số lẻ
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tính số dư: " + ex.Message);
                lblSoDu.Text = "Lỗi";
            }
        }
        private void LoadLichSuGiaoDich(int walletID)
        {
            // Tải dữ liệu cho DataGridView (dgvGiaoDich)
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT 
                                        g.TransactionID, 
                                        d.TenDanhMuc AS N'Danh Mục', 
                                        CASE 
                                            WHEN d.LoaiDanhMuc = N'Chi' THEN g.SoTien * -1
                                            ELSE g.SoTien 
                                        END AS N'Số Tiền',
                                        g.NgayGiaoDich AS N'Ngày', 
                                        g.MoTa AS N'Mô Tả'
                                    FROM GiaoDich g
                                    JOIN DanhMuc d ON g.CategoryID = d.CategoryID
                                    WHERE g.WalletID = @WalletID
                                    ORDER BY g.NgayGiaoDich DESC"; // Mới nhất lên trên

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WalletID", walletID);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvGiaoDich.DataSource = dt;

                        // Tùy chỉnh hiển thị cột Số Tiền
                        if (dgvGiaoDich.Columns.Contains("Số Tiền"))
                        {
                            dgvGiaoDich.Columns["Số Tiền"].DefaultCellStyle.Format = "N0"; // Định dạng số
                            dgvGiaoDich.Columns["Số Tiền"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch sử giao dịch: " + ex.Message);
            }
        }
        private void LoadBieuDoChiTieu(int walletID)
        {
            // Tải dữ liệu cho Chart (chartChiTieu)
            chartChiTieu.Series["SeriesChiTieu"].Points.Clear();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Chỉ lấy các khoản CHI
                    string query = @"SELECT 
                                        d.TenDanhMuc, 
                                        SUM(g.SoTien) AS TongChi
                                    FROM GiaoDich g
                                    JOIN DanhMuc d ON g.CategoryID = d.CategoryID
                                    WHERE g.WalletID = @WalletID AND d.LoaiDanhMuc = N'Chi'
                                    GROUP BY d.TenDanhMuc
                                    HAVING SUM(g.SoTien) > 0";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WalletID", walletID);
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (!reader.HasRows)
                        {
                            chartChiTieu.Titles.Clear();
                            chartChiTieu.Titles.Add("Chưa có dữ liệu chi tiêu cho ví này");
                            return;
                        }

                        chartChiTieu.Titles.Clear();
                        chartChiTieu.Titles.Add("Biểu đồ Chi tiêu theo Danh mục");

                        while (reader.Read())
                        {
                            string tenDanhMuc = reader["TenDanhMuc"].ToString();
                            double tongChi = Convert.ToDouble(reader["TongChi"]);

                            // Thêm điểm dữ liệu vào biểu đồ
                            DataPoint point = new DataPoint(0, tongChi);
                            point.LegendText = $"{tenDanhMuc} ({tongChi:N0} VND)";
                            point.Label = $"{tongChi:N0}"; // Hiển thị số tiền trên miếng bánh

                            chartChiTieu.Series["SeriesChiTieu"].Points.Add(point);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải biểu đồ: " + ex.Message);
            }
        }


        #region Chức năng Hệ thống (Đăng xuất)

        private void menuDangXuat_Click(object sender, EventArgs e)
        {
            // Hiển thị hỏi xác nhận
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                // Xóa session (để an toàn)
                UserSession.UserID = 0;
                UserSession.HoTen = null;
                UserSession.VaiTro = null;

                // Khởi động lại ứng dụng.
                
                Application.Restart();
            }
        }

        #endregion

        #region Chức năng Admin (Backup / Restore) - (Mục 3 file ảnh)

        private void menuBackup_Click(object sender, EventArgs e)
        {
            // 1. Lấy tên CSDL từ chuỗi kết nối
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectionString);
            string dbName = builder.InitialCatalog;

            // 2. Mở hộp thoại SaveFileDialog để người dùng chọn nơi lưu
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Backup Files (*.bak)|*.bak|All Files (*.*)|*.*";
            sfd.FileName = dbName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";
            sfd.Title = "Chọn vị trí lưu file Backup";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string backupPath = sfd.FileName;
                string query = "BACKUP DATABASE @dbName TO DISK = @backupPath";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@dbName", dbName);
                            cmd.Parameters.AddWithValue("@backupPath", backupPath);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Sao lưu CSDL thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi sao lưu CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuRestore_Click(object sender, EventArgs e)
        {
            // 1. Tên CSDL và chuỗi kết nối đến CSDL 'master'
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectionString);
            string dbName = builder.InitialCatalog;
            string serverName = builder.DataSource;
            string userId = builder.UserID;
            string password = builder.Password;

            // Phải kết nối đến 'master' để restore
            string connectionStringMaster = $"Server={serverName};Database=master;User Id={userId};Password={password};";
            if (string.IsNullOrEmpty(userId)) // Xử lý nếu dùng Trusted_Connection
            {
                connectionStringMaster = $"Server={serverName};Database=master;Trusted_Connection=True;";
            }


            // 2. Mở hộp thoại OpenFileDialog để người dùng chọn file .bak
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Backup Files (*.bak)|*.bak|All Files (*.*)|*.*";
            ofd.Title = "Chọn file .bak để phục hồi";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (MessageBox.Show("CẢNH BÁO: Hành động này sẽ ghi đè CSDL hiện tại. Mọi kết nối sẽ bị ngắt. Bạn có chắc chắn?", "Xác nhận Phục hồi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                {
                    return;
                }

                string restorePath = ofd.FileName;

                // 4. Chuỗi lệnh T-SQL (3 bước)
                string queryStep1 = $"ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE";
                string queryStep2 = $"RESTORE DATABASE [{dbName}] FROM DISK = @restorePath WITH REPLACE";
                string queryStep3 = $"ALTER DATABASE [{dbName}] SET MULTI_USER";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionStringMaster))
                    {
                        conn.Open();

                        // Bước 1: Đưa về Single User
                        using (SqlCommand cmd1 = new SqlCommand(queryStep1, conn))
                        {
                            cmd1.ExecuteNonQuery();
                        }

                        // Bước 2: Thực hiện Restore
                        using (SqlCommand cmd2 = new SqlCommand(queryStep2, conn))
                        {
                            cmd2.Parameters.AddWithValue("@restorePath", restorePath);
                            cmd2.ExecuteNonQuery();
                        }

                        // Bước 3: Trả về Multi User
                        using (SqlCommand cmd3 = new SqlCommand(queryStep3, conn))
                        {
                            cmd3.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Phục hồi CSDL thành công! Ứng dụng sẽ khởi động lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Yêu cầu khởi động lại app sau khi restore
                    Application.Restart();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi phục hồi CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // Cố gắng trả lại CSDL về MULTI_USER nếu Restore thất bại
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionStringMaster))
                        {
                            conn.Open();
                            using (SqlCommand cmd3 = new SqlCommand(queryStep3, conn))
                            {
                                cmd3.ExecuteNonQuery();
                            }
                        }
                    }
                    catch { } // Bỏ qua lỗi ở đây
                }
            }
        }

        #endregion

        private void cmbVi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbVi.SelectedValue != null)
            {
                // Lấy WalletID từ ComboBox
                int selectedWalletID = Convert.ToInt32(cmbVi.SelectedValue);

                // Tải tất cả thông tin liên quan đến WalletID
                LoadSoDuHienTai(selectedWalletID);
                CapNhatTabLichSu();
                LoadBieuDoChiTieu(selectedWalletID);
            }
        }


        private void btnThemKhoanChi_Click(object sender, EventArgs e)
        {
            // KIỂM TRA ĐIỀU KIỆN MỚI
            if (cmbVi.DataSource == null || cmbVi.Items.Count == 0)
            {
                // 1. Thông báo
                MessageBox.Show("Bạn cần phải tạo một ví trước khi thêm giao dịch.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 2. Mở form Quản lý Ví
                frmQuanLyVi formVi = new frmQuanLyVi();
                formVi.ShowDialog();

                // 3. Sau khi formVi đóng, tải lại ComboBox
                LoadViTienComboBox();

                // 4. Dừng lại, không chạy code bên dưới
                return;
            }

          
            int selectedWalletID = Convert.ToInt32(cmbVi.SelectedValue);

            // 1. Mở form mới ở chế độ "Chi"
            frmThemGiaoDich formThem = new frmThemGiaoDich(selectedWalletID, "Chi");

            // 2. Hiển thị form
            DialogResult result = formThem.ShowDialog();

            // 3. Nếu người dùng nhấn "Lưu", tải lại dữ liệu
            if (result == DialogResult.OK)
            {
                LoadSoDuHienTai(selectedWalletID);
                CapNhatTabLichSu();
                LoadBieuDoChiTieu(selectedWalletID);
            }
        }

        private void btnThemKhoanThu_Click(object sender, EventArgs e)
        {
            // KIỂM TRA ĐIỀU KIỆN MỚI
            if (cmbVi.DataSource == null || cmbVi.Items.Count == 0)
            {
                // 1. Thông báo
                MessageBox.Show("Bạn cần phải tạo một ví trước khi thêm giao dịch.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 2. Mở form Quản lý Ví
                frmQuanLyVi formVi = new frmQuanLyVi();
                formVi.ShowDialog();

                // 3. Sau khi formVi đóng, tải lại ComboBox
                LoadViTienComboBox();

                // 4. Dừng lại, không chạy code bên dưới
                return;
            }

            int selectedWalletID = Convert.ToInt32(cmbVi.SelectedValue);

            // 1. Mở form mới ở chế độ "Thu"
            frmThemGiaoDich formThem = new frmThemGiaoDich(selectedWalletID, "Thu");

            // 2. Hiển thị form
            DialogResult result = formThem.ShowDialog();

            
            if (result == DialogResult.OK)
            {
                LoadSoDuHienTai(selectedWalletID);
                CapNhatTabLichSu();
                LoadBieuDoChiTieu(selectedWalletID);
            }
        }
        private void menuQL_ViTien_Click(object sender, EventArgs e)
        {
            // 1. Mở form Quản lý Ví
            frmQuanLyVi formVi = new frmQuanLyVi();
            formVi.ShowDialog(); // Hiển thị form và chờ nó đóng lại

            LoadViTienComboBox();
        }
        private void menuQL_DanhMuc_Click(object sender, EventArgs e)
        {
            // 1. Mở form Quản lý Danh mục
            frmQuanLyDanhMuc formDM = new frmQuanLyDanhMuc();
            formDM.ShowDialog(); 

            
        }

        private void menuDoiMatKhau_Click(object sender, EventArgs e)
        {
            // Mở form Đổi mật khẩu
            frmDoiMatKhau formDoiMatKhau = new frmDoiMatKhau();
            formDoiMatKhau.ShowDialog(); 
        }
        private void LoadDanhMucLocComboBox(string loai = "Tất cả")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Lấy danh mục Chung (NULL) và riêng của User
                    string query = @"SELECT CategoryID, TenDanhMuc 
                           FROM DanhMuc 
                           WHERE (UserID = @UserID OR UserID IS NULL)";

                    // Nếu lọc theo loại (Thu/Chi)
                    if (loai != "Tất cả")
                    {
                        query += " AND LoaiDanhMuc = @Loai";
                    }
                    query += " ORDER BY TenDanhMuc";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID);
                        if (loai != "Tất cả")
                        {
                            cmd.Parameters.AddWithValue("@Loai", loai);
                        }

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Thêm một hàng "Tất cả" (ID = 0) vào đầu
                        DataRow newRow = dt.NewRow();
                        newRow["CategoryID"] = 0; // ID 0 cho "Tất cả"
                        newRow["TenDanhMuc"] = "[Tất cả Danh mục]";
                        dt.Rows.InsertAt(newRow, 0);

                        // Gán dữ liệu cho ComboBox
                        cmbDanhMuc_Loc.DataSource = dt;
                        cmbDanhMuc_Loc.DisplayMember = "TenDanhMuc";
                        cmbDanhMuc_Loc.ValueMember = "CategoryID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục lọc: " + ex.Message);
            }
        }

        
        private void cmbLoai_Loc_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lấy loại đang chọn (Tất cả/Thu/Chi)
            string selectedLoai = cmbLoai_Loc.SelectedItem.ToString();

            // Tải lại danh sách danh mục theo loại đó
            LoadDanhMucLocComboBox(selectedLoai);
        }

        
        private void CapNhatTabLichSu()
        {
            // 1. Kiểm tra ví
            if (cmbVi.SelectedValue == null)
            {
                dgvGiaoDich.DataSource = null;
                return;
            }

            // 2. Lấy tất cả giá trị lọc
            int walletID = Convert.ToInt32(cmbVi.SelectedValue);
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);
            string loaiFilter = cmbLoai_Loc.SelectedItem.ToString();
            int categoryFilter = Convert.ToInt32(cmbDanhMuc_Loc.SelectedValue);

            // 3. Lấy Số Dư Bắt Đầu (trước ngày 'tuNgay')
            decimal runningBalance = GetSoDuBatDau(walletID, tuNgay);

            // 4. Xây dựng câu Query
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query gốc (chọn các cột)
                    string query = @"SELECT 
                                g.TransactionID, 
                                d.TenDanhMuc AS N'Danh Mục', 
                                d.LoaiDanhMuc,
                                g.SoTien,
                                CASE 
                                    WHEN d.LoaiDanhMuc = N'Chi' THEN g.SoTien * -1
                                    ELSE g.SoTien 
                                END AS N'Số Tiền Giao Dịch',
                                g.NgayGiaoDich AS N'Ngày', 
                                g.MoTa AS N'Mô Tả'
                            FROM GiaoDich g
                            JOIN DanhMuc d ON g.CategoryID = d.CategoryID
                            WHERE g.WalletID = @WalletID 
                              AND g.NgayGiaoDich BETWEEN @TuNgay AND @DenNgay";

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.Parameters.AddWithValue("@WalletID", walletID);
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                    if (loaiFilter != "Tất cả")
                    {
                        query += " AND d.LoaiDanhMuc = @Loai";
                        cmd.Parameters.AddWithValue("@Loai", loaiFilter);
                    }
                    if (categoryFilter > 0)
                    {
                        query += " AND g.CategoryID = @CategoryID";
                        cmd.Parameters.AddWithValue("@CategoryID", categoryFilter);
                    }

                    // Sắp xếp TĂNG DẦN (ASC) để tính toán
                    query += " ORDER BY g.NgayGiaoDich ASC, g.TransactionID ASC";
                    cmd.CommandText = query;

                    // 5. Tải dữ liệu vào DataTable
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // 6. Thêm cột "Số Dư"
                    dt.Columns.Add("Số Dư", typeof(decimal)); // Thêm cột mới

                    foreach (DataRow row in dt.Rows)
                    {
                        // Lấy số tiền 
                        decimal soTienGiaoDich = Convert.ToDecimal(row["Số Tiền Giao Dịch"]);

                        // Cập nhật số dư
                        runningBalance += soTienGiaoDich;

                        // Gán vào cột "Số Dư"
                        row["Số Dư"] = runningBalance;
                    }

                    // 7. Sắp xếp lại để hiển thị (Giảm dần)
                    dt.DefaultView.Sort = "Ngày DESC, TransactionID DESC";
                    dgvGiaoDich.DataSource = dt.DefaultView;

                    // 8. Định dạng và ẩn các cột không cần thiết
                    if (dgvGiaoDich.Columns.Contains("TransactionID"))
                        dgvGiaoDich.Columns["TransactionID"].Visible = false;
                    if (dgvGiaoDich.Columns.Contains("LoaiDanhMuc"))
                        dgvGiaoDich.Columns["LoaiDanhMuc"].Visible = false;
                    if (dgvGiaoDich.Columns.Contains("SoTien"))
                        dgvGiaoDich.Columns["SoTien"].Visible = false;

                    if (dgvGiaoDich.Columns.Contains("Số Tiền Giao Dịch"))
                    {
                        dgvGiaoDich.Columns["Số Tiền Giao Dịch"].HeaderText = "Số Tiền"; // Đổi tên cột
                        dgvGiaoDich.Columns["Số Tiền Giao Dịch"].DefaultCellStyle.Format = "N0";
                        dgvGiaoDich.Columns["Số Tiền Giao Dịch"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    // --- THÊM ĐỊNH DẠNG CHO CỘT MỚI ---
                    if (dgvGiaoDich.Columns.Contains("Số Dư"))
                    {
                        dgvGiaoDich.Columns["Số Dư"].DefaultCellStyle.Format = "N0";
                        dgvGiaoDich.Columns["Số Dư"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch sử giao dịch: " + ex.Message);
            }
        }      
        private void btnLoc_Click(object sender, EventArgs e)
        {
            
            CapNhatTabLichSu();
        }

        
        private void btnXoaGiaoDich_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng đã chọn hàng nào chưa
            if (dgvGiaoDich.CurrentRow == null || dgvGiaoDich.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn một giao dịch để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Lấy TransactionID từ cột
            int transactionID = Convert.ToInt32(dgvGiaoDich.CurrentRow.Cells["TransactionID"].Value);

            // Lấy WalletID để làm mới (refresh)
            int selectedWalletID = Convert.ToInt32(cmbVi.SelectedValue);

            // 3. Hỏi xác nhận
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa giao dịch này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            // 4. Thực thi lệnh Xóa
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM GiaoDich WHERE TransactionID = @TransactionID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                        cmd.ExecuteNonQuery();
                    }
                }

                // 5. Tải lại TẤT CẢ thông tin
                
                LoadSoDuHienTai(selectedWalletID);
                LoadBieuDoChiTieu(selectedWalletID);
                CapNhatTabLichSu(); // Tải lại lưới
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa giao dịch: " + ex.Message);
            }
        }

        private void dgvGiaoDich_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem người dùng có double-click vào một hàng có dữ liệu không
            // (e.RowIndex >= 0 là hàng hợp lệ, không phải header)
            if (e.RowIndex >= 0 && !dgvGiaoDich.Rows[e.RowIndex].IsNewRow)
            {
                // 1. Lấy TransactionID từ cột 
                int transactionID = Convert.ToInt32(dgvGiaoDich.Rows[e.RowIndex].Cells["TransactionID"].Value);

                // Lấy WalletID 
                int selectedWalletID = Convert.ToInt32(cmbVi.SelectedValue);

                // 2. Mở frmThemGiaoDich bằng CONSTRUCTOR MỚI (chế độ Sửa)
                frmThemGiaoDich formSua = new frmThemGiaoDich(transactionID);

                // 3. Hiển thị form và chờ nó đóng
                DialogResult result = formSua.ShowDialog();

                // 4. Nếu người dùng nhấn "Lưu", tải lại toàn bộ
                if (result == DialogResult.OK)
                {
                    LoadSoDuHienTai(selectedWalletID);
                    CapNhatTabLichSu();
                    LoadBieuDoChiTieu(selectedWalletID);
                }
            }
        }

        private void inBáoCáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem có ví nào được chọn không
            if (cmbVi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một ví để lập báo cáo.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Lấy tất cả thông tin cần thiết
            int selectedWalletID = Convert.ToInt32(cmbVi.SelectedValue);
            string tenVi = cmbVi.Text; // Lấy chữ đang hiển thị
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1); // Lấy đến cuối ngày

            // 3. Tạo và mở form Báo cáo, truyền dữ liệu qua
            frmBaoCao formBaoCao = new frmBaoCao(selectedWalletID, tenVi, tuNgay, denNgay);
            formBaoCao.ShowDialog(); // Hiển thị form báo cáo
        }

        
        // Hàm này dùng để tính số dư của ví TRƯỚC một ngày cụ thể
        private decimal GetSoDuBatDau(int walletID, DateTime truocNgay)
        {
            decimal soDuBatDau = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Lấy số dư ban đầu của ví
                    string querySoDuBanDau = "SELECT SoDuBanDau FROM ViTien WHERE WalletID = @WalletID";
                    using (SqlCommand cmd = new SqlCommand(querySoDuBanDau, conn))
                    {
                        cmd.Parameters.AddWithValue("@WalletID", walletID);
                        var result = cmd.ExecuteScalar();
                        if (result != DBNull.Value) soDuBatDau = Convert.ToDecimal(result);
                    }

                    // 2. Lấy tổng thu/chi trước ngày bắt đầu lọc
                    string queryTruocDo = @"SELECT 
                                        ISNULL(SUM(CASE WHEN d.LoaiDanhMuc = N'Thu' THEN g.SoTien ELSE 0 END), 0) AS TongThu,
                                        ISNULL(SUM(CASE WHEN d.LoaiDanhMuc = N'Chi' THEN g.SoTien ELSE 0 END), 0) AS TongChi
                                    FROM GiaoDich g
                                    JOIN DanhMuc d ON g.CategoryID = d.CategoryID
                                    WHERE g.WalletID = @WalletID AND g.NgayGiaoDich < @TruocNgay";

                    using (SqlCommand cmd = new SqlCommand(queryTruocDo, conn))
                    {
                        cmd.Parameters.AddWithValue("@WalletID", walletID);
                        cmd.Parameters.AddWithValue("@TruocNgay", truocNgay); // Lấy các giao dịch trước 'Từ Ngày'

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            decimal tongThuTruocDo = Convert.ToDecimal(reader["TongThu"]);
                            decimal tongChiTruocDo = Convert.ToDecimal(reader["TongChi"]);
                            soDuBatDau += (tongThuTruocDo - tongChiTruocDo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy số dư đầu kỳ: " + ex.Message);
            }
            return soDuBatDau;
        }
    }
}
