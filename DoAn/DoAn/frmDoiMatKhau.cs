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
    public partial class frmDoiMatKhau : Form
    {
        string connectionString =
                    "Server=CandyK\\SQLLLL;Database=QuanLyThuChiWinforms;User Id=sa;Password=123;TrustServerCertificate=True;";
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string matKhauCu = txtMatKhauCu.Text.Trim();
            string matKhauMoi = txtMatKhauMoi.Text.Trim();
            string xacNhanMatKhau = txtXacNhanMatKhau.Text.Trim();

            // 1. Kiểm tra đầu vào
            if (string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mật khẩu cũ và mới.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                MessageBox.Show("Mật khẩu mới và Xác nhận không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Băm các mật khẩu
            string matKhauCuHash = SecurityHelper.HashPasswordSHA256(matKhauCu);
            string matKhauMoiHash = SecurityHelper.HashPasswordSHA256(matKhauMoi);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 3. Kiểm tra mật khẩu cũ có đúng không
                    string queryCheck = "SELECT COUNT(1) FROM NguoiDung WHERE UserID = @UserID AND MatKhauHash = @MatKhauCuHash";
                    int count = 0;
                    using (SqlCommand cmdCheck = new SqlCommand(queryCheck, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@UserID", UserSession.UserID);
                        cmdCheck.Parameters.AddWithValue("@MatKhauCuHash", matKhauCuHash);

                        count = (int)cmdCheck.ExecuteScalar();
                    }

                    // 4. Nếu mật khẩu cũ đúng (count = 1) -> Cập nhật mật khẩu mới
                    if (count == 1)
                    {
                        string queryUpdate = "UPDATE NguoiDung SET MatKhauHash = @MatKhauMoiHash WHERE UserID = @UserID";
                        using (SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn))
                        {
                            cmdUpdate.Parameters.AddWithValue("@MatKhauMoiHash", matKhauMoiHash);
                            cmdUpdate.Parameters.AddWithValue("@UserID", UserSession.UserID);

                            cmdUpdate.ExecuteNonQuery();

                            MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                    }
                    else
                    {
                        // Mật khẩu cũ sai
                        MessageBox.Show("Mật khẩu cũ không chính xác. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
