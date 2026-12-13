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

namespace XML_QLNOITHAT.UI
{
    public partial class HoaDon : Form
    {
        private const string ConnectionString = "Server=TAM;Database=dbQUANLYNOITHAT;Trusted_Connection=True;";

        public HoaDon()
        {
            InitializeComponent();
        }

        public void SetHoaDonData(int idHoaDon, decimal tongTien, decimal khachTra, decimal tienThua, string nhanVien)
        {
            // Gán dữ liệu vào các TextBox
            txtIDHoaDon.Text = idHoaDon.ToString();
            txtTongTien.Text = tongTien.ToString();
            txtKhachTra.Text = khachTra.ToString();
            txtTienThua.Text = tienThua.ToString();
            txtNhanVien.Text = nhanVien.ToString();
            dtpNgay.Value = DateTime.Now;

            // Load danh sách sản phẩm trong hóa đơn
            LoadSanPham(idHoaDon);
        }

        private void LoadSanPham(int idHoaDon)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = @"SELECT sp.TenSanPham, hsp.SoLuong, sp.DonGia, (hsp.SoLuong * sp.DonGia) AS ThanhTien
                             FROM tbHOADONSANPHAM hsp
                             JOIN tbSANPHAM sp ON hsp.IDSanPham = sp.IDSanPham
                             WHERE hsp.IDHoaDon = @IDHoaDon";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IDHoaDon", idHoaDon);

                    try
                    {
                        conn.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Gán dữ liệu vào DataGridView
                        dataGridViewSanPham.DataSource = dt;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải danh sách sản phẩm: " + ex.Message);
                    }
                }
            }
        }

        internal void SetHoaDonData(int idHoaDon, decimal tongTien, decimal khachTra, decimal tienThua, object nhanVien)
        {
            throw new NotImplementedException();
        }

        private void HoaDon_Load(object sender, EventArgs e)
        {

        }

        private void dataGridViewSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtNhanVien_TextChanged(object sender, EventArgs e)
        {

        }
    }
}