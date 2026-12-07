using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Xml.Linq;
using System.Linq;
using System.Text;

namespace XML_QuanLyNoiThat.Class
{
    class FileXml
    {
   
        public static string Conn = @"Server=TAM;Database=dbQUANLYNOITHAT;Trusted_Connection=True;";

        private string GetFilePath(string fileName)
        {
            return Path.Combine(Application.StartupPath, fileName);
        }

        public object InsertOrUpDateSQL(string sql)
        {
            object result = null;
            string finalSql = sql;
            bool isInsert = sql.Trim().ToUpper().StartsWith("INSERT");

            if (isInsert)
            {
                if (!sql.Trim().EndsWith(";"))
                {
                    finalSql += ";";
                }
                finalSql += " SELECT SCOPE_IDENTITY()";
            }

            using (SqlConnection con = new SqlConnection(Conn))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(finalSql, con);

                    if (isInsert)
                    {
                        result = cmd.ExecuteScalar();
                    }
                    else
                    {
                        result = cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi thực thi SQL: {ex.Message} (SQL: {finalSql})", "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    throw;
                }
            }
            return result;
        }

        public void TaoXML(string bangSQL, string tenFileXML, string tenRootElement)
        {
            SqlConnection con = new SqlConnection(Conn);
            string filePath = GetFilePath(tenFileXML);
            try
            {
                con.Open();
                string sql = "SELECT * FROM " + bangSQL;
                SqlDataAdapter ad = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable(tenRootElement);
                ad.Fill(dt);
                dt.WriteXml(filePath, XmlWriteMode.WriteSchema);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tạo XML từ SQL: {ex.Message}", "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        public DataTable HienThi(string file)
        {
            DataTable dt = new DataTable();
            string FilePath = GetFilePath(file);
            if (File.Exists(FilePath))
            {
                try
                {
                    dt.ReadXml(FilePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi đọc file XML: {ex.Message}", "Lỗi XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dt;
        }

        public void Them(string duongDan, string noiDung)
        {
            string FilePath = GetFilePath(duongDan);
            try
            {
                XDocument doc = XDocument.Load(FilePath);
                XElement root = doc.Root;
                XElement newElement = XElement.Parse(noiDung);
                root.Add(newElement);
                doc.Save(FilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm dữ liệu vào XML: {ex.Message}", "Lỗi XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Sua(string duongDan, string tenFile, string suaTheoTruong, string giaTriTruong, string noiDung)
        {
            string FilePath = GetFilePath(duongDan);
            try
            {
                XDocument doc = XDocument.Load(FilePath);
                XElement elementToUpdate = doc.Descendants(tenFile)
                    .FirstOrDefault(e => e.Element(suaTheoTruong)?.Value == giaTriTruong);
                if (elementToUpdate != null)
                {
                    XElement newElement = XElement.Parse(noiDung);
                    elementToUpdate.ReplaceWith(newElement);
                    doc.Save(FilePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi sửa dữ liệu XML: {ex.Message}", "Lỗi XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Xoa(string duongDan, string tenFileXML, string xoaTheoTruong, string giaTriTruong)
        {
            string fileName = GetFilePath(duongDan);
            try
            {
                XDocument doc = XDocument.Load(fileName);
                doc.Descendants(tenFileXML)
                    .Where(e => e.Element(xoaTheoTruong)?.Value == giaTriTruong)
                    .Remove();
                doc.Save(fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa dữ liệu XML: {ex.Message}", "Lỗi XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void TaoXML(string v)
        {
            throw new NotImplementedException();
        }
    }
}