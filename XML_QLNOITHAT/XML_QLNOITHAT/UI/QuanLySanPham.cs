using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// Khai báo thêm các namespace sau
using System.Data.SqlClient;// Dùng cho SqlConnect, SqlDataAdapter
using System.Xml;           // Dùng cho XmlDocument
using System.Diagnostics;   // Dùng cho Pricess.Start()
using System.IO;            // Dùng cho lớp Path

namespace XML_QLNOITHAT.UI
{
    public partial class QuanLySanPham : Form
    {
        string tenSP;

        int maSP, donGia, slTon, slBan;
        string path = "SanPham.xml";

        public QuanLySanPham()
        {
            InitializeComponent();
        }

        private SqlConnection GetConnection()
        {

            string strCon = "Server=TAM;Database=dbQUANLYNOITHAT;Trusted_Connection=True;";
            return new SqlConnection(strCon);
        }

        private void InsertData(string tenSanPham, decimal donGia, int soLuongTon)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    // IDSanPham được tự động sinh (IDENTITY) và SoLuongDaBan có thể là 0 mặc định
                    string query = "INSERT INTO tbSANPHAM (TenSanPham, DonGia, SoLuongTon, SoLuongDaBan) " +
                                   "VALUES (@TenSanPham, @DonGia, @SoLuongTon, 0)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@TenSanPham", tenSanPham);
                    cmd.Parameters.AddWithValue("@DonGia", donGia);
                    cmd.Parameters.AddWithValue("@SoLuongTon", soLuongTon);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Thêm sản phẩm thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sản phẩm: " + ex.Message);
            }
            finally
            {
                HienThiSanPham(); // Cập nhật DataGridView
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra các trường không được trống
                if (string.IsNullOrWhiteSpace(txt_tenSP.Text) || string.IsNullOrWhiteSpace(txt_donGia.Text) || string.IsNullOrWhiteSpace(txt_slTon.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ Tên sản phẩm, Đơn giá và Số lượng tồn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string tenSP = txt_tenSP.Text.Trim();
                // Chuyển đổi và bắt FormatException
                decimal donGiaDecimal = decimal.Parse(txt_donGia.Text);
                int slTon = int.Parse(txt_slTon.Text);

                InsertData(tenSP, donGiaDecimal, slTon);
            }
            catch (FormatException)
            {
                MessageBox.Show("Đơn giá và Số lượng tồn phải là số nguyên hoặc số hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nhập liệu: " + ex.Message);
            }
        }

        private void HienThiSanPham()
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string query = "SELECT IDSanPham, TenSanPham, DonGia, SoLuongTon, SoLuongDaBan FROM tbSANPHAM";
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, con);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    dtgv_SanPham.DataSource = null;
                    dtgv_SanPham.DataSource = dataTable;
                    dtgv_SanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    if (dtgv_SanPham.Columns.Count > 0)
                    {
                        dtgv_SanPham.Columns["IDSanPham"].HeaderText = "Mã sản phẩm";
                        dtgv_SanPham.Columns["TenSanPham"].HeaderText = "Tên sản phẩm";
                        dtgv_SanPham.Columns["DonGia"].HeaderText = "Đơn giá";
                        dtgv_SanPham.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";
                        dtgv_SanPham.Columns["SoLuongDaBan"].HeaderText = "Số lượng đã bán";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị dữ liệu: " + ex.Message);
            }
        }

        private void QuanLySanPham_Load(object sender, EventArgs e)
        {
            HienThiSanPham();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_maSP.Text))
                {
                    MessageBox.Show("Vui lòng nhập Mã sản phẩm cần xóa hoặc chọn một sản phẩm trên lưới.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                int maSP = int.Parse(txt_maSP.Text); // Khai báo cục bộ
                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm có Mã SP: {maSP}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                {
                    return;
                }
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string query = "DELETE FROM tbSANPHAM WHERE IDSanPham = @IDSanPham";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@IDSanPham", maSP);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xóa sản phẩm thành công!");
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sản phẩm cần xóa.");
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Mã sản phẩm phải là số nguyên.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message);
            }
            finally
            {
                HienThiSanPham(); // Cập nhật DataGridView
            }
        }

        void ViewXML(string path)
        {
            try
            {
                var fullpath = Path.GetFullPath(path);
                Process.Start(new ProcessStartInfo()
                {
                    FileName = fullpath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file XML: " + ex.Message);
            }
        }

        private void lb_taoXML_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string sql = "SELECT IDSanPham, TenSanPham, DonGia, SoLuongTon, SoLuongDaBan FROM tbSANPHAM";
                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable("SANPHAM"); // Đặt tên DataTable để dễ dàng mapping
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Không có dữ liệu Sản Phẩm để xuất ra file XML.");
                        return;
                    }
                    string path = Path.Combine(Application.StartupPath, "SanPham.xml");
                    XmlDocument xmlDoc = new XmlDocument();
                    XmlDeclaration xmlDeclaration = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
                    xmlDoc.AppendChild(xmlDeclaration);
                    XmlElement root = xmlDoc.CreateElement("SANPHAM");
                    xmlDoc.AppendChild(root);
                    foreach (DataRow row in dt.Rows)
                    {
                        XmlElement newSanPham = xmlDoc.CreateElement("SanPham");
                        string id = row["IDSanPham"]?.ToString() ?? "";
                        string ten = row["TenSanPham"]?.ToString() ?? "";
                        string donGia = row["DonGia"]?.ToString() ?? "";
                        string slTon = row["SoLuongTon"]?.ToString() ?? "";
                        string slBan = row["SoLuongDaBan"]?.ToString() ?? "";
                        newSanPham.AppendChild(xmlDoc.CreateElement("IDSanPham")).InnerText = id;
                        newSanPham.AppendChild(xmlDoc.CreateElement("TenSanPham")).InnerText = ten;
                        newSanPham.AppendChild(xmlDoc.CreateElement("DonGia")).InnerText = donGia;
                        newSanPham.AppendChild(xmlDoc.CreateElement("SoLuongTon")).InnerText = slTon;
                        newSanPham.AppendChild(xmlDoc.CreateElement("SoLuongDaBan")).InnerText = slBan;

                        root.AppendChild(newSanPham);
                    }
                    xmlDoc.Save(path);
                    ViewXML(path);

                    MessageBox.Show("Dữ liệu được xuất ra file XML thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chuyển đổi/xuất XML: " + ex.Message);
            }
        }

        private void btn_timKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txt_timKiem.Text.Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                HienThiSanPham();
                return;
            }

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string query = "SELECT IDSanPham, TenSanPham, DonGia, SoLuongTon, SoLuongDaBan FROM tbSANPHAM WHERE TenSanPham LIKE @TuKhoa";
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, con);
                    dataAdapter.SelectCommand.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    dtgv_SanPham.DataSource = null;
                    dtgv_SanPham.DataSource = dataTable;
                    dtgv_SanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    if (dataTable.Rows.Count == 0)
                    {
                        MessageBox.Show($"Không tìm thấy sản phẩm nào khớp với từ khóa: '{tuKhoa}'", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm dữ liệu: " + ex.Message);
            }
        }

        private void dgvRowSelected()
        {
            if (dtgv_SanPham.CurrentRow != null)
            {
                DataGridViewRow selectedRow = dtgv_SanPham.CurrentRow;
                txt_maSP.Text = selectedRow.Cells["IDSanPham"]?.Value?.ToString() ?? string.Empty;
                txt_tenSP.Text = selectedRow.Cells["TenSanPham"]?.Value?.ToString() ?? string.Empty;
                txt_donGia.Text = selectedRow.Cells["DonGia"]?.Value?.ToString() ?? string.Empty;
                txt_slTon.Text = selectedRow.Cells["SoLuongTon"]?.Value?.ToString() ?? string.Empty;
                txt_slBan.Text = selectedRow.Cells["SoLuongDaBan"]?.Value?.ToString() ?? string.Empty;
            }
        }

        private void dtgv_SanPham_SelectionChanged(object sender, EventArgs e)
        {
            dgvRowSelected();
        }

        private void dtgv_SanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvRowSelected();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            try
            {
                maSP = int.Parse(txt_maSP.Text);
                tenSP = txt_tenSP.Text.Trim();
                decimal donGiaDecimal = decimal.Parse(txt_donGia.Text);
                slTon = int.Parse(txt_slTon.Text);
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string query = "UPDATE tbSANPHAM SET TenSanPham = @TenSanPham, DonGia = @DonGia, SoLuongTon = @SoLuongTon WHERE IDSanPham = @IDSanPham";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@IDSanPham", maSP);
                    cmd.Parameters.AddWithValue("@TenSanPham", tenSP);
                    cmd.Parameters.AddWithValue("@DonGia", donGiaDecimal);
                    cmd.Parameters.AddWithValue("@SoLuongTon", slTon);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Sửa sản phẩm thành công!");
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sản phẩm cần sửa.");
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Mã sản phẩm, Đơn giá và Số lượng tồn phải là số nguyên hoặc số hợp lệ.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa sản phẩm: " + ex.Message);
            }
            finally
            {
                HienThiSanPham();
            }
        }
    }
}