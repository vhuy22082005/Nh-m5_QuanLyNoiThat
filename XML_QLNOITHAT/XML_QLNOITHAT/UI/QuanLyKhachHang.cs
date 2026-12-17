
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;
using System.Text;
using System.Diagnostics;
using XML_QuanLyNoiThat.Class;

namespace XML_QLNOITHAT.UI
{
    public partial class QuanLyKhachHang: Form
    {
        KhachHang kh = new KhachHang();
        FileXml Fxml = new FileXml();
        string IDKhachHang, HoTen, NgaySinh, GioiTinh, CCCD, SDT, DiaChi;

        private void QuanLyKhachHang_Load(object sender, EventArgs e)
        {
            FileXml Fxml = new FileXml();
            Fxml.TaoXML("tbKHACHHANG", "KhachHang.xml", "KhachHang");
            hienthiKhachHang();
            dgv_KhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void dgv_KhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvRowSelected();
        }

        private void dgv_KhachHang_SelectionChanged(object sender, EventArgs e)
        {
            dgvRowSelected();
        }

        private void btn_SuaKhachHang_Click(object sender, EventArgs e)
        {
            LoadDuLieu();
            if (string.IsNullOrEmpty(IDKhachHang))
            {
                MessageBox.Show("Vui lòng chọn khách hàng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime dt = date_input_NgaySinh.Value;
                string ngaySinhSQL = dt.ToString("yyyy-MM-dd");
                string ngaySinhXML = dt.ToString("yyyy-MM-dd"); // SỬA: Chuyển sang định dạng chuẩn XML
                string sql = $"UPDATE tbKHACHHANG " +
                                $"SET HoTen = N'{HoTen}', NgaySinh = '{ngaySinhSQL}', GioiTinh = N'{GioiTinh}', " +
                                $"CCCD = '{CCCD}', SDT = '{SDT}', DiaChi = N'{DiaChi}' " +
                                $"WHERE IDKhachHang = '{IDKhachHang}'";

                Fxml.InsertOrUpDateSQL(sql);
                kh.suaKH(IDKhachHang, HoTen, ngaySinhXML, GioiTinh, CCCD, SDT, DiaChi);

                MessageBox.Show("Cập nhật khách hàng thành công!");
                hienthiKhachHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi cập nhật khách hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_XoaKhachHang_Click(object sender, EventArgs e)
        {
            LoadDuLieu(); // Cập nhật IDKhachHang từ control
            string idCanXoa = IDKhachHang;

            if (string.IsNullOrEmpty(idCanXoa))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa khách hàng có Mã KH: {idCanXoa} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    kh.xoaKH(idCanXoa);
                    string sql = $"DELETE FROM tbKHACHHANG WHERE IDKhachHang = '{idCanXoa}'";
                    Fxml.InsertOrUpDateSQL(sql);

                    MessageBox.Show("Xóa khách hàng thành công!");

                    hienthiKhachHang();
                    txt_input_Id.Clear();
                    txt_input_HoTen.Clear();
                    txt_input_CCCD.Clear();
                    txt_input_Sdt.Clear();
                    txt_input_DiaChi.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Có lỗi xảy ra khi xóa khách hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btn_TimKhachHang_Click(object sender, EventArgs e)
        {
            string tenTimKiem = txt_input_Ten_TimKiem.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(tenTimKiem))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = Fxml.HienThi("KhachHang.xml");

                if (dt == null)
                {
                    dgv_KhachHang.DataSource = null;
                    MessageBox.Show("Không có dữ liệu để tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var ketQua = dt.AsEnumerable()
                                .Where(row => (row.Field<string>("HoTen") ?? string.Empty).ToLower().Contains(tenTimKiem));

                if (ketQua.Any())
                {
                    dgv_KhachHang.DataSource = ketQua.CopyToDataTable();
                }
                else
                {
                    dgv_KhachHang.DataSource = null;
                    MessageBox.Show("Không tìm thấy khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                dgv_KhachHang.DataSource = null;
                MessageBox.Show($"Lỗi trong quá trình tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_TaiLai_Click(object sender, EventArgs e)
        {
            hienthiKhachHang();
            txt_input_Ten_TimKiem.Clear();
        }

        private void btn_XemTrenWeb_Click(object sender, EventArgs e)
        {
            try
            {
                string xmlPath = Path.Combine(Application.StartupPath, "KhachHang.xml");

                if (!File.Exists(xmlPath))
                {
                    MessageBox.Show("Không tìm thấy file KhachHang.xml. Vui lòng kiểm tra lại thuộc tính 'Copy to Output Directory' của file XML.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                XDocument xDoc = XDocument.Load(xmlPath);

                StringBuilder htmlBuilder = new StringBuilder();
                htmlBuilder.Append("<html>" +
                                   "<head>" +
                                   "<title>Danh sách khách hàng</title>" +
                                   "</head>" +
                                   "<style>" +
                                   "body { font-family: Arial, sans-serif; margin: 20px; }" +
                                   "h2 { text-align: center; color: #895d2b; }" +
                                   "table{ border:solid 1px black; border-collapse:collapse; width: 80%; margin: 20px auto; }" +
                                   "th, td { border:solid 1px black; text-align: center; padding: 8px; }" +
                                   "th { background-color: #895d2b; color:#fff; }" +
                                   "</style>" +
                                   "<body>");

                htmlBuilder.Append("<h2>Danh sách khách hàng</h2>");
                htmlBuilder.Append("<table border='1'>");
                htmlBuilder.Append("<tr>" +
                                   "<th>Mã KH</th>" +
                                   "<th>Họ Tên</th>" +
                                   "<th>Ngày Sinh</th>" +
                                   "<th>Giới Tính</th>" +
                                   "<th>CCCD</th>" +
                                   "<th>SĐT</th>" +
                                   "<th>Địa Chỉ</th>" +
                                   "</tr>");

                foreach (var khachHang in xDoc.Descendants("KhachHang"))
                {
                    htmlBuilder.Append("<tr>");
                    htmlBuilder.Append($"<td>{khachHang.Element("IDKhachHang")?.Value}</td>");
                    htmlBuilder.Append($"<td>{khachHang.Element("HoTen")?.Value}</td>");
                    htmlBuilder.Append($"<td>{khachHang.Element("NgaySinh")?.Value}</td>");
                    htmlBuilder.Append($"<td>{khachHang.Element("GioiTinh")?.Value}</td>");
                    htmlBuilder.Append($"<td>{khachHang.Element("CCCD")?.Value}</td>");
                    htmlBuilder.Append($"<td>{khachHang.Element("SDT")?.Value}</td>");
                    htmlBuilder.Append($"<td>{khachHang.Element("DiaChi")?.Value}</td>");
                    htmlBuilder.Append("</tr>");
                }

                htmlBuilder.Append("</table>");
                htmlBuilder.Append("</body></html>");

                string tempHtmlPath = Path.Combine(Path.GetTempPath(), "KhachHang.html");
                File.WriteAllText(tempHtmlPath, htmlBuilder.ToString(), Encoding.UTF8);
                Process.Start(new ProcessStartInfo
                {
                    FileName = tempHtmlPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btn_ThemKhachHang_Click(object sender, EventArgs e)
        {
            LoadDuLieu();

            try
            {
                DateTime dt = date_input_NgaySinh.Value;
                string ngaySinhChuan = dt.ToString("yyyy-MM-dd");
                string sql = $"INSERT INTO tbKHACHHANG (HoTen, NgaySinh, GioiTinh, CCCD, SDT, DiaChi) " +
                             $"VALUES (N'{HoTen}', '{ngaySinhChuan}', N'{GioiTinh}', '{CCCD}', '{SDT}', N'{DiaChi}')";
                object result = Fxml.InsertOrUpDateSQL(sql);
                if (result == null || result == DBNull.Value)
                {
                    MessageBox.Show("Thêm khách hàng thất bại hoặc không lấy được ID mới từ cơ sở dữ liệu. Vui lòng kiểm tra dữ liệu đầu vào (CCCD/SDT) và hàm Fxml.InsertOrUpDateSQL.", "Lỗi Thêm dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                IDKhachHang = result.ToString();
                kh.themKH(
                    IDKhachHang,
                    HoTen,
                    ngaySinhChuan, // SỬA: Dùng định dạng yyyy-MM-dd cho XML
                    GioiTinh,
                    CCCD,
                    SDT,
                    DiaChi
                );
                MessageBox.Show("Thêm khách hàng thành công!");
                hienthiKhachHang();
                txt_input_Id.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi khi thêm khách hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public QuanLyKhachHang()
        {
            InitializeComponent();
            InitCboData();
        }
        public void hienthiKhachHang()
        {
            try
            {
                DataTable dt = Fxml.HienThi("KhachHang.xml");

                if (dt == null || dt.Rows.Count == 0) // Kiểm tra nếu không có dữ liệu
                {
                    dgv_KhachHang.DataSource = null;
                    return;
                }

                dgv_KhachHang.DataSource = dt;
                if (dgv_KhachHang.Columns.Count > 0)
                {
                    if (dgv_KhachHang.Columns.Contains("IDKhachHang"))
                        dgv_KhachHang.Columns["IDKhachHang"].HeaderText = "Mã KH";
                    if (dgv_KhachHang.Columns.Contains("HoTen"))
                        dgv_KhachHang.Columns["HoTen"].HeaderText = "Họ Tên";
                    if (dgv_KhachHang.Columns.Contains("NgaySinh"))
                        dgv_KhachHang.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                    if (dgv_KhachHang.Columns.Contains("GioiTinh"))
                        dgv_KhachHang.Columns["GioiTinh"].HeaderText = "Giới Tính";
                    if (dgv_KhachHang.Columns.Contains("CCCD"))
                        dgv_KhachHang.Columns["CCCD"].HeaderText = "CCCD";
                    if (dgv_KhachHang.Columns.Contains("SDT"))
                        dgv_KhachHang.Columns["SDT"].HeaderText = "Số Điện Thoại";
                    if (dgv_KhachHang.Columns.Contains("DiaChi"))
                        dgv_KhachHang.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                    dgv_KhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hiển thị dữ liệu khách hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void LoadDuLieu()
        {
            IDKhachHang = txt_input_Id.Text.Trim();
            HoTen = txt_input_HoTen.Text.Trim();
            GioiTinh = cbo_input_GioiTinh.Text.Trim();
            CCCD = txt_input_CCCD.Text.Trim();
            SDT = txt_input_Sdt.Text.Trim();
            DiaChi = txt_input_DiaChi.Text.Trim();
        }
        private void dgvRowSelected()
        {
            if (dgv_KhachHang.CurrentRow != null)
            {
                int d = dgv_KhachHang.CurrentRow.Index;
                if (dgv_KhachHang.Columns.Count > 0)
                {
                    txt_input_Id.Text = dgv_KhachHang.Rows[d].Cells["IDKhachHang"]?.Value?.ToString() ?? "";
                    txt_input_HoTen.Text = dgv_KhachHang.Rows[d].Cells["HoTen"]?.Value?.ToString() ?? "";
                    string ngaySinhStr = dgv_KhachHang.Rows[d].Cells["NgaySinh"]?.Value?.ToString();
                    if (DateTime.TryParse(ngaySinhStr, out DateTime ngaySinh))
                    {
                        date_input_NgaySinh.Value = ngaySinh;
                    }
                    cbo_input_GioiTinh.Text = dgv_KhachHang.Rows[d].Cells["GioiTinh"]?.Value?.ToString() ?? "Khác";
                    txt_input_CCCD.Text = dgv_KhachHang.Rows[d].Cells["CCCD"]?.Value?.ToString() ?? "";
                    txt_input_Sdt.Text = dgv_KhachHang.Rows[d].Cells["SDT"]?.Value?.ToString() ?? "";
                    txt_input_DiaChi.Text = dgv_KhachHang.Rows[d].Cells["DiaChi"]?.Value?.ToString() ?? "";
                }
            }
        }
        private void InitCboData()
        {
            cbo_input_GioiTinh.Items.Clear();
            cbo_input_GioiTinh.Items.Add("Nam");
            cbo_input_GioiTinh.Items.Add("Nữ");
            cbo_input_GioiTinh.Items.Add("Khác");
            if (cbo_input_GioiTinh.Items.Count > 0)
            {
                cbo_input_GioiTinh.SelectedIndex = 0;
            }
        } 
    }
}
