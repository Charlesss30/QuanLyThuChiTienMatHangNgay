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
    public partial class frmQuanLyVi : Form
    {
        string connectionString =
                    "Server=CandyK\\SQLLLL;Database=QuanLyThuChiWinforms;User Id=sa;Password=123;TrustServerCertificate=True;"; private int _selectedWalletID = 0;

        public frmQuanLyVi()
        {
            InitializeComponent();
        }

        private void frmQuanLyVi_Load(object sender, EventArgs e)
        {
            LoadDanhSachVi();
            ResetControls();
        }

        private void LoadDanhSachVi()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT WalletID, TenVi, SoDuBanDau FROM ViTien WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvViTien.DataSource = dt;

                        // Tùy chỉnh hiển thị cột
                        dgvViTien.Columns["WalletID"].Visible = false; // Ẩn cột ID
                        dgvViTien.Columns["TenVi"].HeaderText = "Tên Ví";
                        dgvViTien.Columns["SoDuBanDau"].HeaderText = "Số Dư Ban Đầu";
                        dgvViTien.Columns["SoDuBanDau"].DefaultCellStyle.Format = "N0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách ví: " + ex.Message);
            }
        }

        // Hàm xóa sạch các ô nhập
        private void ResetControls()
        {
            txtTenVi.Clear();
            numSoDuBanDau.Value = 0;
            _selectedWalletID = 0; // Reset ID đang chọn
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        // Khi bấm vào một hàng trong lưới
        private void dgvViTien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dgvViTien.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = dgvViTien.Rows[e.RowIndex];

                // Lấy dữ liệu từ lưới
                _selectedWalletID = Convert.ToInt32(row.Cells["WalletID"].Value);
                txtTenVi.Text = row.Cells["TenVi"].Value.ToString();
                numSoDuBanDau.Value = Convert.ToDecimal(row.Cells["SoDuBanDau"].Value);

                // Bật/tắt nút
                btnThem.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetControls();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenVi = txtTenVi.Text.Trim();
            decimal soDuBanDau = numSoDuBanDau.Value;

            if (string.IsNullOrEmpty(tenVi))
            {
                MessageBox.Show("Tên ví không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO ViTien (TenVi, SoDuBanDau, UserID) VALUES (@TenVi, @SoDuBanDau, @UserID)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenVi", tenVi);
                        cmd.Parameters.AddWithValue("@SoDuBanDau", soDuBanDau);
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Thêm ví mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachVi(); // Tải lại lưới
                        ResetControls(); // Xóa các ô
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm ví: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string tenVi = txtTenVi.Text.Trim();
            decimal soDuBanDau = numSoDuBanDau.Value;

            if (_selectedWalletID == 0) return; // Không có gì được chọn

            if (string.IsNullOrEmpty(tenVi))
            {
                MessageBox.Show("Tên ví không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE ViTien SET TenVi = @TenVi, SoDuBanDau = @SoDuBanDau WHERE WalletID = @WalletID AND UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenVi", tenVi);
                        cmd.Parameters.AddWithValue("@SoDuBanDau", soDuBanDau);
                        cmd.Parameters.AddWithValue("@WalletID", _selectedWalletID);
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Cập nhật ví thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachVi();
                        ResetControls();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật ví: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedWalletID == 0) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa ví này? (Lưu ý: Bạn không thể xóa ví nếu nó vẫn còn giao dịch)", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM ViTien WHERE WalletID = @WalletID AND UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@WalletID", _selectedWalletID);
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Xóa ví thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachVi();
                        ResetControls();
                    }
                }
            }
            catch (SqlException ex)
            {
                // Bắt lỗi FOREIGN KEY (Mã lỗi 547)
                // FK_GiaoDich_ViTien ON DELETE NO ACTION
                if (ex.Number == 547)
                {
                    MessageBox.Show("Không thể xóa ví này vì nó đã có giao dịch. Hãy xóa các giao dịch của ví này trước.", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa ví: " + ex.Message);
            }
        }
    }
}
