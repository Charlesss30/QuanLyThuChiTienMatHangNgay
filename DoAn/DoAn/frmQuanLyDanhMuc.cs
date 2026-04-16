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
    public partial class frmQuanLyDanhMuc : Form
    {
        string connectionString =
                    "Server=CandyK\\SQLLLL;Database=QuanLyThuChiWinforms;User Id=sa;Password=123;TrustServerCertificate=True;"; private int _selectedCategoryID = 0;
        // Biến tạm để xem danh mục đang chọn có phải là "Chung" không
        private bool _isChung = false;

        public frmQuanLyDanhMuc()
        {
            InitializeComponent();
        }

        private void frmQuanLyDanhMuc_Load(object sender, EventArgs e)
        {
            LoadDanhMuc();
            ResetControls();
        }

        private void LoadDanhMuc()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Lấy danh mục Chung (UserID IS NULL) và riêng của User
                    // Thêm cột 'LoaiSoHuu' để phân biệt
                    string query = @"SELECT 
                                        CategoryID, 
                                        TenDanhMuc, 
                                        LoaiDanhMuc, 
                                        CASE 
                                            WHEN UserID IS NULL THEN N'Chung' 
                                            ELSE N'Cá nhân' 
                                        END AS LoaiSoHuu,
                                        UserID
                                    FROM DanhMuc 
                                    WHERE UserID = @UserID OR UserID IS NULL 
                                    ORDER BY LoaiDanhMuc, TenDanhMuc";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvDanhMuc.DataSource = dt;

                        // Tùy chỉnh hiển thị cột
                        dgvDanhMuc.Columns["CategoryID"].Visible = false; // Ẩn cột ID
                        dgvDanhMuc.Columns["UserID"].Visible = false; // Ẩn cột UserID
                        dgvDanhMuc.Columns["TenDanhMuc"].HeaderText = "Tên Danh Mục";
                        dgvDanhMuc.Columns["LoaiDanhMuc"].HeaderText = "Loại (Thu/Chi)";
                        dgvDanhMuc.Columns["LoaiSoHuu"].HeaderText = "Sở Hữu";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách danh mục: " + ex.Message);
            }
        }

        private void ResetControls()
        {
            txtTenDanhMuc.Clear();
            cmbLoaiDanhMuc.SelectedIndex = 0; // Mặc định là "Chi"
            _selectedCategoryID = 0;
            _isChung = false;

            // Cho phép Thêm, vô hiệu hóa Sửa/Xóa
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtTenDanhMuc.Enabled = true;
            cmbLoaiDanhMuc.Enabled = true;
        }

        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dgvDanhMuc.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = dgvDanhMuc.Rows[e.RowIndex];

                // Lấy dữ liệu
                _selectedCategoryID = Convert.ToInt32(row.Cells["CategoryID"].Value);
                txtTenDanhMuc.Text = row.Cells["TenDanhMuc"].Value.ToString();
                cmbLoaiDanhMuc.SelectedItem = row.Cells["LoaiDanhMuc"].Value.ToString();

                // Kiểm tra xem có phải "Chung" không
                _isChung = (row.Cells["LoaiSoHuu"].Value.ToString() == "Chung");

                if (_isChung)
                {
                    // Nếu là "Chung" -> KHÔNG cho Sửa/Xóa/Thêm
                    btnThem.Enabled = false;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    txtTenDanhMuc.Enabled = false;
                    cmbLoaiDanhMuc.Enabled = false;
                }
                else
                {
                    // Nếu là "Cá nhân" -> KHÔNG cho Thêm, cho Sửa/Xóa
                    btnThem.Enabled = false;
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    txtTenDanhMuc.Enabled = true;
                    cmbLoaiDanhMuc.Enabled = true;
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetControls();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenDM = txtTenDanhMuc.Text.Trim();
            string loaiDM = cmbLoaiDanhMuc.SelectedItem.ToString();

            if (string.IsNullOrEmpty(tenDM))
            {
                MessageBox.Show("Tên danh mục không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Khi Thêm, luôn gán UserID của người dùng hiện tại
                    string query = "INSERT INTO DanhMuc (TenDanhMuc, LoaiDanhMuc, UserID) VALUES (@Ten, @Loai, @UserID)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Ten", tenDM);
                        cmd.Parameters.AddWithValue("@Loai", loaiDM);
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Thêm danh mục mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhMuc();
                        ResetControls();
                    }
                }
            }
            catch (SqlException ex)
            {
                // Bắt lỗi vi phạm Ràng buộc UNIQUE (Tên + Loại + UserID)
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Tên danh mục này đã tồn tại cho loại (Thu/Chi) bạn chọn.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm danh mục: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_selectedCategoryID == 0 || _isChung) return;

            string tenDM = txtTenDanhMuc.Text.Trim();
            string loaiDM = cmbLoaiDanhMuc.SelectedItem.ToString();

            if (string.IsNullOrEmpty(tenDM))
            {
                MessageBox.Show("Tên danh mục không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Chỉ sửa được danh mục của mình (UserID = @UserID)
                    string query = "UPDATE DanhMuc SET TenDanhMuc = @Ten, LoaiDanhMuc = @Loai WHERE CategoryID = @CatID AND UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Ten", tenDM);
                        cmd.Parameters.AddWithValue("@Loai", loaiDM);
                        cmd.Parameters.AddWithValue("@CatID", _selectedCategoryID);
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Cập nhật danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhMuc();
                        ResetControls();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Tên danh mục này đã tồn tại cho loại (Thu/Chi) bạn chọn.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật danh mục: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedCategoryID == 0 || _isChung) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa danh mục này? (Lưu ý: Bạn không thể xóa danh mục nếu nó vẫn còn giao dịch)", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Chỉ xóa được danh mục của mình
                    string query = "DELETE FROM DanhMuc WHERE CategoryID = @CatID AND UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CatID", _selectedCategoryID);
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Xóa danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhMuc();
                        ResetControls();
                    }
                }
            }
            catch (SqlException ex)
            {
                // Bắt lỗi FOREIGN KEY (Mã lỗi 547)
                // Do ràng buộc FK_GiaoDich_DanhMuc ON DELETE NO ACTION
                if (ex.Number == 547)
                {
                    MessageBox.Show("Không thể xóa danh mục này vì nó đã có giao dịch. Hãy xóa các giao dịch thuộc danh mục này trước.", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa danh mục: " + ex.Message);
            }
        }
    }
}
