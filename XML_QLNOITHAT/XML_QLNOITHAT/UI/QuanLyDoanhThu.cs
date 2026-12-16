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
    public partial class QuanLyDoanhThu : Form
    {
        public QuanLyDoanhThu()
        {
            InitializeComponent();
        }

        private void btnXuatDoanhThu_Click(object sender, EventArgs e)
        {
            string query = "";
            if (radioButtonTuan.Checked)
            {
                query = @"SELECT 
                    DATEPART(YEAR, NgayTaoHoaDon) AS Nam, 
                    DATEPART(WEEK, NgayTaoHoaDon) AS Tuan, 
                    SUM(TongTien) AS TongDoanhThu
                  FROM tbHOADON
                  GROUP BY DATEPART(YEAR, NgayTaoHoaDon), DATEPART(WEEK, NgayTaoHoaDon)
                  ORDER BY Nam, Tuan";
            }
            else if (radioButtonThang.Checked)
            {
                query = @"SELECT 
                    DATEPART(YEAR, NgayTaoHoaDon) AS Nam, 
                    DATEPART(MONTH, NgayTaoHoaDon) AS Thang, 
                    SUM(TongTien) AS TongDoanhThu
                  FROM tbHOADON
                  GROUP BY DATEPART(YEAR, NgayTaoHoaDon), DATEPART(MONTH, NgayTaoHoaDon)
                  ORDER BY Nam, Thang";
            }
            else if (radioButtonNam.Checked)
            {
                query = @"SELECT 
                    DATEPART(YEAR, NgayTaoHoaDon) AS Nam, 
                    SUM(TongTien) AS TongDoanhThu
                  FROM tbHOADON
                  GROUP BY DATEPART(YEAR, NgayTaoHoaDon)
                  ORDER BY Nam";
            }
            else
            {
                MessageBox.Show("Vui lòng chọn khoảng thời gian!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadDoanhThu(query);
        }

        private void LoadDoanhThu(string query)
        {
            string connectionString = "Server=TAM;Database=dbQUANLYNOITHAT;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                    if (dt.Columns.Contains("TongDoanhThu"))
                    {
                        dataGridView1.Columns["TongDoanhThu"].DefaultCellStyle.Format = "N0"; // Định dạng số có dấu phẩy ngăn cách hàng nghìn
                        dataGridView1.Columns["TongDoanhThu"].HeaderText = "Tổng Doanh Thu";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải dữ liệu doanh thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void QuanLyDoanhThu_Load(object sender, EventArgs e)
        {
            radioButtonThang.Checked = true;
            btnXuatDoanhThu_Click(sender, e);
        }
    }
}