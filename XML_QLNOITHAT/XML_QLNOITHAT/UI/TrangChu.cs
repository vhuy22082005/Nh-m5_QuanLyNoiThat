using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XML_QLNOITHAT.UI
{
    public partial class TrangChu : Form
    {
        public TrangChu()
        {
            InitializeComponent();
        }
        private void label2_Click(object sender, EventArgs e)
        {
            ShowFormInPanel(new QuanLyNhanVien(), "NHAN VIEN");
        }
        private void ShowFormInPanel(Form formToShow, string tenMuc)
        {
            this.panel_Content.Controls.Clear();
            formToShow.TopLevel = false;
            formToShow.FormBorderStyle = FormBorderStyle.None;
            formToShow.Dock = DockStyle.Fill;
            this.panel_Content.Controls.Add(formToShow);
            formToShow.Show();
            label_TenMuc.Text = tenMuc;
        }
        private void label3_Click(object sender, EventArgs e)
        {
            ShowFormInPanel(new QuanLyKhachHang(), "KHACH HANG");
        }
        private void label4_Click(object sender, EventArgs e)
        {
            ShowFormInPanel(new QuanLySanPham(), "QUẢN LÝ SẢN PHẨM");
        }
        private void label_DoanhThu_Click(object sender, EventArgs e)
        {
            ShowFormInPanel(new QuanLyDoanhThu(), "DOANH THU");
        }
        private void label6_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Đăng xuất",
                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Ẩn form hiện tại (TrangChuNV)
                this.Hide();

                // Hiển thị lại form Đăng Nhập
                Form1 loginForm = new Form1();
                loginForm.Show();

                // Giải phóng bộ nhớ của form hiện tại
                this.Dispose();
            }
        }

        private void panel_viewBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel_Content_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel_app_name_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void panel_titile_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label_TenMuc_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
