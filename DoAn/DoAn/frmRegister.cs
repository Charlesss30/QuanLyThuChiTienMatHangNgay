using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Net.Mail;
using System.ComponentModel; 

namespace DoAn
{
    public partial class frmRegister : Form
    {
        string connectionString =
                "Server=CandyK\\SQLLLL;Database=QuanLyThuChiWinforms;User Id=sa;Password=123;TrustServerCertificate=True;";
        public frmRegister()
        {
            InitializeComponent();
        }

        
        private void btnDangKy_Click(object sender, EventArgs e)
        {
            // 1. Kích hoạt tất cả các sự kiện 'Validating'
            // Nếu có 1 lỗi, nó sẽ return false
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Vui lòng sửa các lỗi được chỉ ra.", "Lỗi Dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy lại giá trị
            string hoTen = txtHoTen_DK.Text.Trim();
            string tenDangNhap = txtTenDangNhap_DK.Text.Trim();
            string email = txtEmail_DK.Text.Trim();
            string matKhau = txtMatKhau_DK.Text.Trim();

            // 2. Băm mật khẩu 
            string matKhauHash = SecurityHelper.HashPasswordSHA256(matKhau);

            // 3. Thêm vào CSDL 
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, Email, VaiTro) " +
                                   "VALUES (@TenDangNhap, @MatKhauHash, @HoTen, @Email, N'User')";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                        cmd.Parameters.AddWithValue("@MatKhauHash", matKhauHash);
                        cmd.Parameters.AddWithValue("@HoTen", hoTen);
                        cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đăng ký tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Đăng ký thất bại. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    errorProvider1.SetError(txtTenDangNhap_DK, "Tên đăng nhập này đã tồn tại.");
                    MessageBox.Show("Tên đăng nhập này đã tồn tại. Vui lòng chọn tên khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkChuyenSangLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        

        private void txtHoTen_DK_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtHoTen_DK.Text.Trim()))
            {
                errorProvider1.SetError(txtHoTen_DK, "Họ tên không được để trống.");
                // e.Cancel = true; // Bắt buộc người dùng phải sửa
            }
            else
            {
                errorProvider1.SetError(txtHoTen_DK, ""); // Xóa lỗi
            }
        }

        private void txtTenDangNhap_DK_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenDangNhap_DK.Text.Trim()))
            {
                errorProvider1.SetError(txtTenDangNhap_DK, "Tên đăng nhập không được để trống.");
            }
            else
            {
                errorProvider1.SetError(txtTenDangNhap_DK, ""); // Xóa lỗi
            }
        }

        private void txtEmail_DK_Validating(object sender, CancelEventArgs e)
        {
            string email = txtEmail_DK.Text.Trim();

            // Email là tùy chọn, nên nếu rỗng thì bỏ qua
            if (string.IsNullOrEmpty(email))
            {
                errorProvider1.SetError(txtEmail_DK, "");
                return;
            }

           // Kiểm tra định dạng email
            if (!email.Contains("@") || !email.Contains(".") || email.LastIndexOf(".") < email.IndexOf("@"))
            {
                errorProvider1.SetError(txtEmail_DK, "Định dạng email không hợp lệ. (Phải có @ và .)");
            }
            else
            {
                // Nếu hợp lệ, xóa lỗi
                errorProvider1.SetError(txtEmail_DK, "");
            }
        }

        private void txtMatKhau_DK_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtMatKhau_DK.Text.Trim()))
            {
                errorProvider1.SetError(txtMatKhau_DK, "Mật khẩu không được để trống.");
            }
            else
            {
                errorProvider1.SetError(txtMatKhau_DK, "");
            }
        }

        private void txtXacNhanMatKhau_DK_Validating(object sender, CancelEventArgs e)
        {
            if (txtMatKhau_DK.Text.Trim() != txtXacNhanMatKhau_DK.Text.Trim())
            {
                errorProvider1.SetError(txtXacNhanMatKhau_DK, "Mật khẩu xác nhận không khớp.");
            }
            else
            {
                errorProvider1.SetError(txtXacNhanMatKhau_DK, "");
            }
        }
        private void txtHoTen_DK_KeyPress(object sender, KeyPressEventArgs e)
        {
            // e.KeyChar là phím người dùng vừa gõ

            // Chỉ cho phép gõ CHỮ CÁI (Tiếng Việt có dấu vẫn là chữ cái)
            if (!char.IsLetter(e.KeyChar) &&

                // Cho phép gõ phím KHOẢNG TRẮNG (Space)
                !char.IsSeparator(e.KeyChar) &&

                // Cho phép gõ các phím ĐIỀU KHIỂN (như Backspace, Delete)
                !char.IsControl(e.KeyChar))
            {
                // Nếu phím gõ KHÔNG PHẢI là 3 loại trên (ví dụ: là SỐ hoặc KÝ TỰ ĐẶC BIỆT)
                // thì HỦY phím gõ đó.
                e.Handled = true;
            }
        }
    }
}