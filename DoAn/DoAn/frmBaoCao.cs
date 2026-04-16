using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace DoAn
{
    public partial class frmBaoCao : Form
    {
        string connectionString =
                    "Server=CandyK\\SQLLLL;Database=QuanLyThuChiWinforms;User Id=sa;Password=123;TrustServerCertificate=True;";    
        private int _walletID;
        private string _tenVi;
        private DateTime _tuNgay;
        private DateTime _denNgay;

        // Constructor để nhận dữ liệu từ frmMain
        public frmBaoCao(int walletID, string tenVi, DateTime tuNgay, DateTime denNgay)
        {
            InitializeComponent();

            _walletID = walletID;
            _tenVi = tenVi;
            _tuNgay = tuNgay;
            _denNgay = denNgay;
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            
            lblVi.Text = $"Ví: {_tenVi}";
            lblThoiGian.Text = $"Từ ngày: {_tuNgay.ToString("dd/MM/yyyy")} - Đến ngày: {_denNgay.ToString("dd/MM/yyyy")}";

            LoadDataBaoCao();
        }

        private void LoadDataBaoCao()
        {
            // Dùng Culture Info để định dạng tiền
            CultureInfo culture = new CultureInfo("vi-VN");
            decimal tongThu = 0;
            decimal tongChi = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    //Tải dữ liệu cho Lưới (DataGridView)
                    
                    string queryGrid = @"SELECT 
                                        d.TenDanhMuc AS N'Danh Mục', 
                                        CASE 
                                            WHEN d.LoaiDanhMuc = N'Chi' THEN g.SoTien * -1
                                            ELSE g.SoTien 
                                        END AS N'Số Tiền',
                                        g.NgayGiaoDich AS N'Ngày', 
                                        g.MoTa AS N'Mô Tả'
                                    FROM GiaoDich g
                                    JOIN DanhMuc d ON g.CategoryID = d.CategoryID
                                    WHERE g.WalletID = @WalletID AND g.NgayGiaoDich BETWEEN @TuNgay AND @DenNgay
                                    ORDER BY g.NgayGiaoDich DESC";

                    using (SqlCommand cmd = new SqlCommand(queryGrid, conn))
                    {
                        cmd.Parameters.AddWithValue("@WalletID", _walletID);
                        cmd.Parameters.AddWithValue("@TuNgay", _tuNgay);
                        cmd.Parameters.AddWithValue("@DenNgay", _denNgay);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvBaoCao.DataSource = dt;

                        // Định dạng cột
                        if (dgvBaoCao.Columns.Contains("Số Tiền"))
                        {
                            dgvBaoCao.Columns["Số Tiền"].DefaultCellStyle.Format = "N0";
                            dgvBaoCao.Columns["Số Tiền"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                    }

                    // Lấy Tổng Thu và Tổng Chi
                    string queryTotals = @"SELECT 
                                            d.LoaiDanhMuc, 
                                            ISNULL(SUM(g.SoTien), 0) AS TongTien
                                        FROM GiaoDich g
                                        JOIN DanhMuc d ON g.CategoryID = d.CategoryID
                                        WHERE g.WalletID = @WalletID AND g.NgayGiaoDich BETWEEN @TuNgay AND @DenNgay
                                        GROUP BY d.LoaiDanhMuc";

                    using (SqlCommand cmd = new SqlCommand(queryTotals, conn))
                    {
                        cmd.Parameters.AddWithValue("@WalletID", _walletID);
                        cmd.Parameters.AddWithValue("@TuNgay", _tuNgay);
                        cmd.Parameters.AddWithValue("@DenNgay", _denNgay);

                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            if (reader["LoaiDanhMuc"].ToString() == "Thu")
                            {
                                tongThu = Convert.ToDecimal(reader["TongTien"]);
                            }
                            else if (reader["LoaiDanhMuc"].ToString() == "Chi")
                            {
                                tongChi = Convert.ToDecimal(reader["TongTien"]);
                            }
                        }
                    }
                }

                // 3. Cập nhật các Label tổng kết
                lblTongThu.Text = tongThu.ToString("C0", culture);
                lblTongChi.Text = tongChi.ToString("C0", culture);
                lblChenhLech.Text = (tongThu - tongChi).ToString("C0", culture);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message);
            }
        }


        

        
        private void btnExport_Click(object sender, EventArgs e)
        {
            // 1. Mở hộp thoại SaveFileDialog
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV File (*.csv)|*.csv";
            sfd.FileName = $"BaoCao_{_tenVi.Replace(" ", "")}_{DateTime.Now.ToString("yyyyMMdd")}.csv";
            sfd.Title = "Lưu file Báo cáo";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string filePath = sfd.FileName;
                try
                {
                    // Sửa lỗi font
                    using (StreamWriter sw = new StreamWriter(filePath, false, new UTF8Encoding(true)))
                    {
                        // Hàm nội bộ giúp bọc dữ liệu trong dấu " "
                        Func<string, string> EscapeCsvCell = (cell) =>
                        {
                            if (string.IsNullOrEmpty(cell))
                            {
                                return "\"\""; // Ô rỗng
                            }
                            // Thay thế 1 dấu " bằng 2 dấu ""
                            string escapedCell = cell.Replace("\"", "\"\"");
                            // Bọc toàn bộ ô bằng dấu "
                            return $"\"{escapedCell}\"";
                        };

                        //Ghi thông tin chung 
                        sw.WriteLine(EscapeCsvCell(lblTieuDe.Text));
                        sw.WriteLine(EscapeCsvCell(lblVi.Text));
                        sw.WriteLine(EscapeCsvCell(lblThoiGian.Text));
                        sw.WriteLine(); // Dòng trống

                        // Ghi Tiêu đề cột (Headers)
                        string headerLine = "";
                        for (int i = 0; i < dgvBaoCao.Columns.Count; i++)
                        {
                            // DÙNG DẤU CHẤM PHẨY (;)
                            headerLine += EscapeCsvCell(dgvBaoCao.Columns[i].HeaderText) + ";";
                        }
                        sw.WriteLine(headerLine.TrimEnd(';')); // Xóa dấu ; cuối

                        // Ghi Dữ liệu từng hàng 
                        foreach (DataGridViewRow row in dgvBaoCao.Rows)
                        {
                            if (row.IsNewRow) continue;

                            string rowLine = "";
                            for (int i = 0; i < dgvBaoCao.Columns.Count; i++)
                            {
                                string formattedValue = (row.Cells[i].FormattedValue ?? "").ToString();

                                // DÙNG DẤU CHẤM PHẨY (;)
                                rowLine += EscapeCsvCell(formattedValue) + ";";
                            }
                            sw.WriteLine(rowLine.TrimEnd(';')); // Xóa dấu ; cuối
                        }

                        // Ghi phần Tổng kết (Tách 2 cột)
                        sw.WriteLine(); // Dòng trống
                                        // DÙNG DẤU CHẤM PHẨY (;)
                        sw.WriteLine($"\"Tổng Thu:\";{EscapeCsvCell(lblTongThu.Text)}");
                        sw.WriteLine($"\"Tổng Chi:\";{EscapeCsvCell(lblTongChi.Text)}");
                        sw.WriteLine($"\"Chênh lệch:\";{EscapeCsvCell(lblChenhLech.Text)}");
                    }

                    MessageBox.Show("Xuất file báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
