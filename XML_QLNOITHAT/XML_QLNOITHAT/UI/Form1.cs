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
using XML_QLNOITHAT.UI;

namespace XML_QLNOITHAT
{
    public partial class Form1 : Form
    {
        public static int LoggedInNhanVienID;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
         
            string connectionString = "Server=TAM;Database=dbQUANLYNOITHAT;Trusted_Connection=True;";
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT IDNhanVien, Quyen FROM tbTAIKHOAN WHERE TenDangNhap = @username AND MatKhau = @password";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);

                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        string role = reader["Quyen"].ToString();
                        LoggedInNhanVienID = reader["IDNhanVien"] != DBNull.Value ? Convert.ToInt32(reader["IDNhanVien"]) : -1;

                        MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (role == "Nhân viên" && LoggedInNhanVienID != -1)
                        {
                            this.Hide();
                            TrangChuNV trangChuNhanVien = new TrangChuNV();
                            trangChuNhanVien.Show();
                        }
                        else if (role == "Admin")
                        {
                            this.Hide();
                            TrangChu trangChuAdmin = new TrangChu();
                            trangChuAdmin.Show();
                        }
                        else
                        {
                            MessageBox.Show("Tài khoản không được liên kết với nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}