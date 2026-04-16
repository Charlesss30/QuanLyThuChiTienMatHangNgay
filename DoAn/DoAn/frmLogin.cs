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
    public partial class frmLogin : Form
    {
        
        string connectionString =
                    "Server=CandyK\\SQLLLL;Database=QuanLyThuChiWinforms;User Id=sa;Password=123;TrustServerCertificate=True;";
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            // 1. Kiểm tra đầu vào
            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập Tên đăng nhập và Mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Băm mật khẩu người dùng nhập vào để so sánh
            string matKhauHash = SecurityHelper.HashPasswordSHA256(matKhau);

            // 3. Truy vấn CSDL
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT UserID, HoTen, VaiTro FROM NguoiDung WHERE TenDangNhap = @TenDangNhap AND MatKhauHash = @MatKhauHash";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                        cmd.Parameters.AddWithValue("@MatKhauHash", matKhauHash);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Đăng nhập thành công!
                                // Lưu thông tin người dùng vào Session
                                UserSession.UserID = Convert.ToInt32(reader["UserID"]);
                                UserSession.HoTen = reader["HoTen"].ToString();
                                UserSession.VaiTro = reader["VaiTro"].ToString();

                                // Mở Màn hình chính (frmMain) và ẩn form Đăng nhập
                                this.Hide();
                                frmMain mainForm = new frmMain();

                                // Khi frmMain đóng, frmLogin cũng đóng (kết thúc app)
                                mainForm.FormClosed += (s, args) => this.Close();
                                mainForm.Show();
                            }
                            else
                            {
                                // Đăng nhập thất bại
                                MessageBox.Show("Tên đăng nhập hoặc Mật khẩu không chính xác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkChuyenSangDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở form Đăng ký
            
            frmRegister registerForm = new frmRegister();
            registerForm.ShowDialog();
        }
    }
}
