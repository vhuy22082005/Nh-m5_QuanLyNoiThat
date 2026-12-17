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
    public partial class CaNhanNhanVien : Form
    {
        public CaNhanNhanVien()
        {
            InitializeComponent();
            LoadThongTinNhanVien();
        }

        private void LoadThongTinNhanVien()
        {
            if (Form1.LoggedInNhanVienID == -1)
            {
                MessageBox.Show("Không tìm thấy thông tin nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Đổi từ NHUQUYNH\SQLEXPRESS01 sang Server TAM theo SSMS
            string connectionString = "Server=TAM;Database=dbQUANLYNOITHAT;Trusted_Connection=True;";
            string query = "SELECT * FROM tbNHANVIEN WHERE IDNhanVien = @IDNhanVien";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IDNhanVien", Form1.LoggedInNhanVienID);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txt_input_Id.Text = reader["IDNhanVien"].ToString();
                        txt_input_HoTen.Text = reader["HoTen"].ToString();
                        cbo_input_GioiTinh.Text = reader["GioiTinh"].ToString();
                        date_input_NgaySinh.Value = Convert.ToDateTime(reader["NgaySinh"]);
                        txt_input_Sdt.Text = reader["SDT"].ToString();
                        txt_input_Cccd.Text = reader["CCCD"].ToString();
                        txt_input_Email.Text = reader["Email"].ToString();
                        txt_input_TinhThanhPho.Text = reader["TinhThanhPho"].ToString();
                        txt_input_QuanHuyen.Text = reader["QuanHuyen"].ToString();
                        txt_input_TenDuong.Text = reader["TenDuong"].ToString();
                        txt_input_SoNha.Text = reader["SoNha"].ToString();
                        date_input_NgayBatDau.Value = Convert.ToDateTime(reader["NgayBatDauLamViec"]);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy thông tin nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải thông tin nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CaNhanNhanVien_Load(object sender, EventArgs e)
        {
        }
    }
}