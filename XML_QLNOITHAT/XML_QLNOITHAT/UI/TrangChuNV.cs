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
    public partial class TrangChuNV: Form
    {
        public TrangChuNV()
        {
            InitializeComponent();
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
        private void label2_Click(object sender, EventArgs e)
        {
            ShowFormInPanel(new CaNhanNhanVien(), "NHAN VIEN");
        }

        private void label3_Click(object sender, EventArgs e)
        {

            ShowFormInPanel(new QuanLyKhachHang(), "KHACH HANG");
        }
        private void label4_Click(object sender, EventArgs e)
        {
            ShowFormInPanel(new DonHang(), "QUẢN LÝ SẢN PHẨM");
        }

        private void label6_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Đăng xuất",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Dispose();
            }
        }
    }
}
