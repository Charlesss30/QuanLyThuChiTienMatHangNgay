using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmThemGiaoDich : Form
    {

        string connectionString =
                    "Server=CandyK\\SQLLLL;Database=QuanLyThuChiWinforms;User Id=sa;Password=123;TrustServerCertificate=True;";
        
        private int _currentWalletID;
        private string _loaiGiaoDich; // Sẽ là 'Thu' hoặc 'Chi'

        private bool _isEditMode = false;
        private int _editTransactionID = 0;

        public frmThemGiaoDich(int walletID, string loaiGiaoDich)
        {
            InitializeComponent();
            _currentWalletID = walletID;
            _loaiGiaoDich = loaiGiaoDich;
            _isEditMode = false; 
        }

      
        public frmThemGiaoDich(int transactionID)
        {
            InitializeComponent();
            _editTransactionID = transactionID;
            _isEditMode = true;
        }

        private void frmThemGiaoDich_Load(object sender, EventArgs e)
        {
            if (_isEditMode)
            {
                
                lblTieuDe.Text = "SỬA GIAO DỊCH";
                this.Text = "Sửa Giao Dịch";
                LoadDataForEdit(); 
            }
            else
            {
                
                if (_loaiGiaoDich == "Chi")
                {
                    lblTieuDe.Text = "THÊM KHOẢN CHI MỚI";
                    lblTieuDe.ForeColor = Color.Red;
                    this.Text = "Thêm Khoản Chi";
                }
                else
                {
                    lblTieuDe.Text = "THÊM KHOẢN THU MỚI";
                    lblTieuDe.ForeColor = Color.Green;
                    this.Text = "Thêm Khoản Thu";
                }
                LoadDanhMuc();
            }
            dtpNgayGiaoDich.MaxDate = DateTime.Now;
        }
        private void LoadDataForEdit()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Lấy chi tiết giao dịch VÀ loại danh mục (Thu/Chi)
                    string query = @"SELECT g.SoTien, g.NgayGiaoDich, g.MoTa, g.CategoryID, g.WalletID, d.LoaiDanhMuc
                           FROM GiaoDich g
                           JOIN DanhMuc d ON g.CategoryID = d.CategoryID
                           WHERE g.TransactionID = @TransactionID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TransactionID", _editTransactionID);
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            // 1. Đổ dữ liệu vào controls
                            numSoTien.Value = Convert.ToDecimal(reader["SoTien"]);
                            dtpNgayGiaoDich.Value = Convert.ToDateTime(reader["NgayGiaoDich"]);
                            txtMoTa.Text = reader["MoTa"].ToString();

                            // 2. Lưu lại thông tin
                            int categoryID = Convert.ToInt32(reader["CategoryID"]);
                            _loaiGiaoDich = reader["LoaiDanhMuc"].ToString(); // Cần cho hàm LoadDanhMuc
                            _currentWalletID = Convert.ToInt32(reader["WalletID"]); // Cần cho hàm Lưu

                            // 3. Đặtđề màu tiêu
                            if (_loaiGiaoDich == "Chi")
                                lblTieuDe.ForeColor = Color.Red;
                            else
                                lblTieuDe.ForeColor = Color.Green;

                            // 4. Tải danh sách danh mục
                            LoadDanhMuc();

                            // 5. Chọn đúng danh mục cũ
                            cmbDanhMuc.SelectedValue = categoryID;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu giao dịch: " + ex.Message);
                this.Close();
            }
        }

        private void LoadDanhMuc()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Lấy danh mục CỦA NGƯỜI DÙNG NÀY (hoặc danh mục chung)
                    // VÀ LỌC THEO LOẠI (Thu/Chi)
                    string query = @"SELECT CategoryID, TenDanhMuc 
                                   FROM DanhMuc 
                                   WHERE (UserID = @UserID OR UserID IS NULL) 
                                     AND LoaiDanhMuc = @LoaiDanhMuc
                                   ORDER BY TenDanhMuc";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID);
                        cmd.Parameters.AddWithValue("@LoaiDanhMuc", _loaiGiaoDich);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbDanhMuc.DataSource = dt;
                        cmbDanhMuc.DisplayMember = "TenDanhMuc";
                        cmbDanhMuc.ValueMember = "CategoryID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục: " + ex.Message);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu
            if (cmbDanhMuc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một danh mục.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (numSoTien.Value <= 0)
            {
                MessageBox.Show("Số tiền phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Lấy dữ liệu từ Form
            int categoryID = Convert.ToInt32(cmbDanhMuc.SelectedValue);
            decimal soTien = numSoTien.Value;
            DateTime ngayGiaoDich = dtpNgayGiaoDich.Value;
            string moTa = txtMoTa.Text.Trim();

            // 3. Insert hoặc Update CSDL
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query;
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;

                    if (_isEditMode)
                    {
                        // CHẾ ĐỘ SỬA -> CHẠY UPDATE 
                        query = @"UPDATE GiaoDich 
                        SET SoTien = @SoTien, NgayGiaoDich = @NgayGiaoDich, 
                            MoTa = @MoTa, CategoryID = @CategoryID, WalletID = @WalletID
                        WHERE TransactionID = @TransactionID";

                        cmd.Parameters.AddWithValue("@TransactionID", _editTransactionID);
                        cmd.Parameters.AddWithValue("@WalletID", _currentWalletID); // Đã lấy từ LoadDataForEdit
                    }
                    else
                    {
                        //  CHẾ ĐỘ THÊM -> CHẠY INSERT 
                        query = @"INSERT INTO GiaoDich (SoTien, NgayGiaoDich, MoTa, WalletID, CategoryID)
                          VALUES (@SoTien, @NgayGiaoDich, @MoTa, @WalletID, @CategoryID)";

                        cmd.Parameters.AddWithValue("@WalletID", _currentWalletID); // Đã lấy từ Constructor
                    }

                    // Gán các tham số chung
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@SoTien", soTien);
                    cmd.Parameters.AddWithValue("@NgayGiaoDich", ngayGiaoDich);
                    cmd.Parameters.AddWithValue("@MoTa", moTa);
                    cmd.Parameters.AddWithValue("@CategoryID", categoryID);

                    cmd.ExecuteNonQuery();

                    // Báo cho frmMain biết là đã Lưu 
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu giao dịch: " + ex.Message);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            // Báo cho frmMain biết là đã Hủy
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
