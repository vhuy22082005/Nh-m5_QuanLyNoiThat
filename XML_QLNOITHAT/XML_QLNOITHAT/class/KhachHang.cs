using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace XML_QuanLyNoiThat.Class
{
   
        class KhachHang
        {
            FileXml Fxml = new FileXml();
            private XElement TaoKhachHangElement(string IDKhachHang, string HoTen, string NgaySinh, string GioiTinh, string CCCD, string SDT, string DiaChi)
            {
                return new XElement("KhachHang",
                    new XElement("IDKhachHang", IDKhachHang),
                    new XElement("HoTen", HoTen),
                    new XElement("NgaySinh", NgaySinh),
                    new XElement("GioiTinh", GioiTinh),
                    new XElement("CCCD", CCCD),
                    new XElement("SDT", SDT),
                    new XElement("DiaChi", DiaChi)
                );
            }
            public void themKH(string IDKhachHang, string HoTen, string NgaySinh, string GioiTinh, string CCCD, string SDT, string DiaChi)
            {
                XElement newElement = TaoKhachHangElement(IDKhachHang, HoTen, NgaySinh, GioiTinh, CCCD, SDT, DiaChi);
                Fxml.Them("KhachHang.xml", newElement.ToString());
            }

            public void suaKH(string IDKhachHang, string HoTen, string NgaySinh, string GioiTinh, string CCCD, string SDT, string DiaChi)
            {
                XElement newElement = TaoKhachHangElement(IDKhachHang, HoTen, NgaySinh, GioiTinh, CCCD, SDT, DiaChi);
                Fxml.Sua("KhachHang.xml", "KhachHang", "IDKhachHang", IDKhachHang, newElement.ToString());
            }

            public void xoaKH(string IDKhachHang)
            {
                Fxml.Xoa("KhachHang.xml", "KhachHang", "IDKhachHang", IDKhachHang);
            }
        }
    }