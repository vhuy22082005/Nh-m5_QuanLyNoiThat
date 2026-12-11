using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XML_QLNOITHAT.UI
{
    public partial class DonHang : Form
    {
        private const string ConnectionString = "Server=TAM;Database=dbQUANLYNOITHAT;Trusted_Connection=True;";

        public DonHang()
        {
            InitializeComponent();
            LoadComboBoxData();
            LoadComboBoxDataKH();
        }

        private void LoadComboBoxData()
        {
            DataTable dt = new DataTable();
            string query = "SELECT IDSanPham, TenSanPham, DonGia FROM tbSANPHAM"; // Tên bảng và cột của bạn
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);

                        cmbTenSanPham.DataSource = dt;
                        cmbTenSanPham.DisplayMember = "TenSanPham"; // Hiển thị tên sản phẩm
                        cmbTenSanPham.ValueMember = "IDSanPham"; // Giá trị ẩn
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                    }
                }
            }
        }

        private void LoadComboBoxDataKH()
        {
            DataTable dt = new DataTable();
            string query = "SELECT IDKhachHang, HoTen FROM tbKHACHHANG"; // Tên bảng và cột của bạn
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);

                        cmbTenKhachHang.DataSource = dt;
                        cmbTenKhachHang.DisplayMember = "HoTen"; // Hiển thị tên sản phẩm
                        cmbTenKhachHang.ValueMember = "IDKhachHang"; // Giá trị ẩn
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Button2_Click(object sender, EventArgs e)
        {
            int idKhachHang = Convert.ToInt32(cmbTenKhachHang.SelectedValue);
            int idSanPham = Convert.ToInt32(cmbTenSanPham.SelectedValue);
            int soLuong = Convert.ToInt32(numSoLuong.Value);
            decimal donGia = Convert.ToDecimal(txtDonGia.Text);

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                // Kiểm tra nếu đã có hóa đơn của khách hàng
                string checkInvoiceQuery = "SELECT IDHoaDon FROM tbHOADON WHERE IDKhachHang = @IDKhachHang";
                SqlCommand cmdCheckInvoice = new SqlCommand(checkInvoiceQuery, conn);
                cmdCheckInvoice.Parameters.AddWithValue("@IDKhachHang", idKhachHang);
                object result = cmdCheckInvoice.ExecuteScalar();

                int idHoaDon;
                if (result != null)
                {
                    idHoaDon = Convert.ToInt32(result);
                }
                else
                {
                    // Tạo hóa đơn mới nếu chưa có
                    string insertInvoiceQuery = @"INSERT INTO tbHOADON (IDKhachHang, NgayTaoHoaDon, TongTien, IDNhanVien) 
                                                  OUTPUT INSERTED.IDHoaDon 
                                                  VALUES (@IDKhachHang, GETDATE(), 0, 12)";
                    SqlCommand cmdInsertInvoice = new SqlCommand(insertInvoiceQuery, conn);
                    cmdInsertInvoice.Parameters.AddWithValue("@IDKhachHang", idKhachHang);
                    idHoaDon = (int)cmdInsertInvoice.ExecuteScalar();
                }

                // Thêm sản phẩm vào hóa đơn
                string insertDetailQuery = @"INSERT INTO tbHOADONSANPHAM (IDHoaDon, IDSanPham, SoLuong, MoTa) 
                                             VALUES (@IDHoaDon, @IDSanPham, @SoLuong, '')";
                SqlCommand cmdInsertDetail = new SqlCommand(insertDetailQuery, conn);
                cmdInsertDetail.Parameters.AddWithValue("@IDHoaDon", idHoaDon);
                cmdInsertDetail.Parameters.AddWithValue("@IDSanPham", idSanPham);
                cmdInsertDetail.Parameters.AddWithValue("@SoLuong", soLuong);
                cmdInsertDetail.ExecuteNonQuery();

                // Cập nhật tổng tiền hóa đơn
                string updateInvoiceQuery = @"UPDATE tbHOADON 
                                              SET TongTien = TongTien + (@SoLuong * @DonGia) 
                                              WHERE IDHoaDon = @IDHoaDon";
                SqlCommand cmdUpdateInvoice = new SqlCommand(updateInvoiceQuery, conn);
                cmdUpdateInvoice.Parameters.AddWithValue("@SoLuong", soLuong);
                cmdUpdateInvoice.Parameters.AddWithValue("@DonGia", donGia);
                cmdUpdateInvoice.Parameters.AddWithValue("@IDHoaDon", idHoaDon);
                cmdUpdateInvoice.ExecuteNonQuery();

                conn.Close();
            }
            LoadDataGridView();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lấy thông tin sản phẩm từ DataRowView của ComboBox
            DataRowView selectedRow = cmbTenSanPham.SelectedItem as DataRowView;

            if (selectedRow != null)
            {
                // Hiển thị đơn giá lên TextBox (ví dụ: txtDonGia)
                txtDonGia.Text = selectedRow["DonGia"].ToString(); // Cột DonGia từ DataTable
            }
        }

        private void LoadDataGridView()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"SELECT 
                                    kh.IDKhachHang, kh.HoTen, 
                                    sp.IDSanPham, sp.TenSanPham, 
                                    hsp.SoLuong, sp.DonGia
                                 FROM tbHOADON hd
                                 JOIN tbKHACHHANG kh ON hd.IDKhachHang = kh.IDKhachHang
                                 JOIN tbHOADONSANPHAM hsp ON hd.IDHoaDon = hsp.IDHoaDon
                                 JOIN tbSANPHAM sp ON hsp.IDSanPham = sp.IDSanPham";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int currentUserID = 1;
            int idKhachHang = Convert.ToInt32(cmbTenKhachHang.SelectedValue);
            int idSanPham = Convert.ToInt32(cmbTenSanPham.SelectedValue);
            int soLuong = Convert.ToInt32(numSoLuong.Value);
            decimal donGia = Convert.ToDecimal(txtDonGia.Text);

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();

                    // 2. Kiểm tra nếu đã có hóa đơn của khách hàng
                    string checkInvoiceQuery = "SELECT IDHoaDon FROM tbHOADON WHERE IDKhachHang = @IDKhachHang AND NgayTaoHoaDon >= CAST(GETDATE() AS DATE)";
                    SqlCommand cmdCheckInvoice = new SqlCommand(checkInvoiceQuery, conn);
                    cmdCheckInvoice.Parameters.AddWithValue("@IDKhachHang", idKhachHang);
                    object result = cmdCheckInvoice.ExecuteScalar();

                    int idHoaDon;
                    if (result != null && result != DBNull.Value)
                    {
                        idHoaDon = Convert.ToInt32(result);
                    }
                    else
                    {
                        // 3. Tạo hóa đơn mới nếu chưa có
                        // SỬA: Thay IDNhanVien gán cứng bằng tham số @IDNhanVien
                        string insertInvoiceQuery = @"INSERT INTO tbHOADON (IDKhachHang, NgayTaoHoaDon, TongTien, IDNhanVien) 
                                             OUTPUT INSERTED.IDHoaDon 
                                             VALUES (@IDKhachHang, GETDATE(), 0, @IDNhanVien)";
                        SqlCommand cmdInsertInvoice = new SqlCommand(insertInvoiceQuery, conn);
                        cmdInsertInvoice.Parameters.AddWithValue("@IDKhachHang", idKhachHang);
                        cmdInsertInvoice.Parameters.AddWithValue("@IDNhanVien", currentUserID); // SỬ DỤNG ID của nhân viên đang đăng nhập

                        // Lỗi Foreign Key thường xảy ra ở đây nếu currentUserID không hợp lệ
                        idHoaDon = (int)cmdInsertInvoice.ExecuteScalar();
                    }

                    // 4. Thêm sản phẩm vào chi tiết hóa đơn
                    string insertDetailQuery = @"INSERT INTO tbHOADONSANPHAM (IDHoaDon, IDSanPham, SoLuong, MoTa) 
                                         VALUES (@IDHoaDon, @IDSanPham, @SoLuong, '')";
                    SqlCommand cmdInsertDetail = new SqlCommand(insertDetailQuery, conn);
                    cmdInsertDetail.Parameters.AddWithValue("@IDHoaDon", idHoaDon);
                    cmdInsertDetail.Parameters.AddWithValue("@IDSanPham", idSanPham);
                    cmdInsertDetail.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdInsertDetail.ExecuteNonQuery();

                    // 5. Cập nhật tổng tiền hóa đơn
                    string updateInvoiceQuery = @"UPDATE tbHOADON 
                                         SET TongTien = TongTien + (@SoLuong * @DonGia) 
                                         WHERE IDHoaDon = @IDHoaDon";
                    SqlCommand cmdUpdateInvoice = new SqlCommand(updateInvoiceQuery, conn);
                    cmdUpdateInvoice.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdUpdateInvoice.Parameters.AddWithValue("@DonGia", donGia);
                    cmdUpdateInvoice.Parameters.AddWithValue("@IDHoaDon", idHoaDon);
                    cmdUpdateInvoice.ExecuteNonQuery();

                    conn.Close();
                    MessageBox.Show("Thêm sản phẩm vào hóa đơn thành công!");
                }
                catch (SqlException ex)
                {
                    // Bắt lỗi SQL cụ thể
                    MessageBox.Show($"Lỗi Cơ sở dữ liệu: {ex.Message}. Vui lòng kiểm tra ID Khách hàng, ID Sản phẩm và ID Nhân viên có tồn tại trong hệ thống không.", "Lỗi Thêm Hóa Đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Đã xảy ra lỗi không xác định: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Load lại DataGridView
            LoadDataGridView();
        }

        private void DonHang_Load(object sender, EventArgs e)
        {
            // Load dữ liệu vào combobox Khách Hàng và Sản Phẩm
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlDataAdapter khAdapter = new SqlDataAdapter("SELECT IDKhachHang, HoTen FROM tbKHACHHANG", conn);
                DataTable khTable = new DataTable();
                khAdapter.Fill(khTable);
                cmbTenKhachHang.DataSource = khTable;
                cmbTenKhachHang.DisplayMember = "HoTen";
                cmbTenKhachHang.ValueMember = "IDKhachHang";

                SqlDataAdapter spAdapter = new SqlDataAdapter("SELECT IDSanPham, TenSanPham, DonGia FROM tbSANPHAM", conn);
                DataTable spTable = new DataTable();
                spAdapter.Fill(spTable);
                cmbTenSanPham.DataSource = spTable;
                cmbTenSanPham.DisplayMember = "TenSanPham";
                cmbTenSanPham.ValueMember = "IDSanPham";
                txtDonGia.DataBindings.Add("Text", spTable, "DonGia");
            }

            LoadDataGridView();

            LoadComboBoxTimKH();
            cmbTimKhachHang.SelectedIndexChanged += cmbTimKhachHang_SelectedIndexChanged;
        }

        private void LoadComboBoxTimKH()
        {
            DataTable dt = new DataTable();
            string query = "SELECT IDKhachHang, HoTen FROM tbKHACHHANG"; // Tên bảng và cột của bạn
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);

                        cmbTimKhachHang.DataSource = dt;
                        cmbTimKhachHang.DisplayMember = "HoTen"; // Hiển thị tên sản phẩm
                        cmbTimKhachHang.ValueMember = "IDKhachHang"; // Giá trị ẩn
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                    }
                }
            }
        }

        private void cmbTimKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTimKhachHang.SelectedValue != null)
            {
                int idKhachHang = Convert.ToInt32((cmbTimKhachHang.SelectedValue as DataRowView)?["IDKhachHang"] ?? cmbTimKhachHang.SelectedValue);

                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    string query1 = @"SELECT 
                            kh.IDKhachHang, 
                            kh.HoTen AS TenKhachHang,
                            hd.IDHoaDon, 
                            sp.IDSanPham,
                            sp.TenSanPham, 
                            SUM(hsp.SoLuong * sp.DonGia) AS TongTien
                         FROM 
                            tbKHACHHANG kh
                         JOIN 
                            tbHOADON hd ON kh.IDKhachHang = hd.IDKhachHang
                         JOIN 
                            tbHOADONSANPHAM hsp ON hd.IDHoaDon = hsp.IDHoaDon
                         JOIN 
                            tbSANPHAM sp ON hsp.IDSanPham = sp.IDSanPham
                         WHERE 
                            kh.IDKhachHang = @IDKhachHang
                         GROUP BY 
                            kh.IDKhachHang, kh.HoTen, hd.IDHoaDon, sp.IDSanPham, sp.TenSanPham
                         ORDER BY 
                            hd.IDHoaDon";

                    string query2 = @"SELECT SUM(hsp.SoLuong * sp.DonGia) AS TongTien
                         FROM tbHOADON hd
                         JOIN tbHOADONSANPHAM hsp ON hd.IDHoaDon = hsp.IDHoaDon
                         JOIN tbSANPHAM sp ON hsp.IDSanPham = sp.IDSanPham
                         WHERE hd.IDKhachHang = @IDKhachHang";

                    // Truy vấn để lấy thông tin KhachTra và TienThua
                    string query3 = @"SELECT TOP 1 KhachTra, TienThua
                         FROM tbHOADON
                         WHERE IDKhachHang = @IDKhachHang
                         ORDER BY NgayTaoHoaDon DESC";

                    using (SqlCommand cmd = new SqlCommand(query1, conn))
                    {
                        cmd.Parameters.AddWithValue("@IDKhachHang", idKhachHang);
                        try
                        {
                            conn.Open();
                            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridView1.DataSource = dt; // Hiển thị danh sách sản phẩm đã mua
                            conn.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi tải danh sách sản phẩm: " + ex.Message);
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(query2, conn))
                    {
                        cmd.Parameters.AddWithValue("@IDKhachHang", idKhachHang);

                        try
                        {
                            conn.Open();
                            object result = cmd.ExecuteScalar();
                            if (result != DBNull.Value && result != null)
                            {
                                txtTongTien.Text = result.ToString(); // Gán tổng tiền vào ô txtTongTien
                            }
                            else
                            {
                                txtTongTien.Text = "0";
                            }
                            conn.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi tính tổng tiền: " + ex.Message);
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(query3, conn))
                    {
                        cmd.Parameters.AddWithValue("@IDKhachHang", idKhachHang);

                        try
                        {
                            conn.Open();
                            SqlDataReader reader = cmd.ExecuteReader();

                            if (reader.Read()) // Kiểm tra xem có dữ liệu không
                            {
                                txt_KhachTra.Text = reader["KhachTra"] != DBNull.Value ? reader["KhachTra"].ToString() : "0";
                                txt_TienThua.Text = reader["TienThua"] != DBNull.Value ? reader["TienThua"].ToString() : "0";
                            }
                            else
                            {
                                // Nếu không có dữ liệu, đặt giá trị mặc định
                                txt_KhachTra.Text = "0";
                                txt_TienThua.Text = "0";
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi tải thông tin khách trả: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Không có ID khách hàng được chọn.");
                return;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtTongTien.Text, out decimal tongTien) &&
               decimal.TryParse(txt_KhachTra.Text, out decimal khachTra))
            {
                if (khachTra >= tongTien)
                {
                    decimal tienThua = khachTra - tongTien;
                    txt_TienThua.Text = tienThua.ToString(); // Gán kết quả vào ô txtTienThua

                    // Cập nhật chỉ cột KhachTra trong tbHOADON
                    using (SqlConnection conn = new SqlConnection(ConnectionString))
                    {
                        string updateQuery = @"UPDATE tbHOADON
                                       SET KhachTra = @KhachTra
                                       WHERE IDHoaDon = @IDHoaDon";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            // Giả sử bạn đã có IDHoaDon được chọn từ giao diện
                            int idHoaDon = GetSelectedIDHoaDon(); // Hàm lấy IDHoaDon từ DataGridView

                            cmd.Parameters.AddWithValue("@KhachTra", khachTra);
                            cmd.Parameters.AddWithValue("@IDHoaDon", idHoaDon);

                            try
                            {
                                conn.Open();
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Cập nhật Khách Trả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Lỗi khi cập nhật Khách Trả: " + ex.Message);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Số tiền khách trả không đủ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_TienThua.Text = "0";
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập đúng số tiền!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetSelectedIDHoaDon()
        {
            if (dataGridView1.CurrentRow != null)
            {
                return Convert.ToInt32(dataGridView1.CurrentRow.Cells["IDHoaDon"].Value);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return -1; // Giá trị không hợp lệ
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int idHoaDon = GetCurrentHoaDon(); // Hàm lấy ID hóa đơn hiện tại
            decimal tongTien = Convert.ToDecimal(txtTongTien.Text);
            decimal khachTra = Convert.ToDecimal(txt_KhachTra.Text);
            decimal tienThua = Convert.ToDecimal(txt_TienThua.Text);
            string nhanVien = "Võ Minh Trí"; // Giả định tên nhân viên
            HoaDon frmHoaDon = new HoaDon();
            frmHoaDon.SetHoaDonData(idHoaDon, tongTien, khachTra, tienThua, nhanVien);
            frmHoaDon.ShowDialog();
        }

        private int GetCurrentHoaDon()
        {
            int idHoaDon = -1;
            int idKhachHang = Convert.ToInt32(cmbTimKhachHang.SelectedValue); // Lấy ID khách hàng từ ComboBox

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"SELECT TOP 1 IDHoaDon 
                         FROM tbHOADON
                         WHERE IDKhachHang = @IDKhachHang
                         ORDER BY NgayTaoHoaDon DESC"; // Lấy hóa đơn mới nhất của khách hàng

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IDKhachHang", idKhachHang);

                    try
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar(); // Lấy giá trị IDHoaDon

                        if (result != null && result != DBNull.Value)
                        {
                            idHoaDon = Convert.ToInt32(result);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi lấy ID hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            return idHoaDon;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int idHoaDon = GetCurrentHoaDon(); // Hàm lấy ID hóa đơn hiện tại
            decimal tongTien = Convert.ToDecimal(txtTongTien.Text);
            decimal khachTra = Convert.ToDecimal(txt_KhachTra.Text);
            decimal tienThua = Convert.ToDecimal(txt_TienThua.Text);
            string nhanVien = "Trân Đặng Như Quỳnh";
            HoaDon frmHoaDon = new HoaDon();
            frmHoaDon.SetHoaDonData(idHoaDon, tongTien, khachTra, tienThua, nhanVien);
            frmHoaDon.ShowDialog();
        }
    }
}