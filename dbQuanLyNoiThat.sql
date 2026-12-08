IF DB_ID('dbQUANLYNOITHAT') IS NULL
    CREATE DATABASE dbQUANLYNOITHAT;
GO

USE dbQUANLYNOITHAT;
GO

-- Xóa bảng theo đúng thứ tự quan hệ
IF OBJECT_ID('tbHOADONSANPHAM', 'U') IS NOT NULL DROP TABLE tbHOADONSANPHAM;
IF OBJECT_ID('tbHOADON', 'U') IS NOT NULL DROP TABLE tbHOADON;
IF OBJECT_ID('tbSANPHAM', 'U') IS NOT NULL DROP TABLE tbSANPHAM;
IF OBJECT_ID('tbTAIKHOAN', 'U') IS NOT NULL DROP TABLE tbTAIKHOAN;
IF OBJECT_ID('tbKHACHHANG', 'U') IS NOT NULL DROP TABLE tbKHACHHANG;
IF OBJECT_ID('tbNHANVIEN', 'U') IS NOT NULL DROP TABLE tbNHANVIEN;
GO

/* =======================
     TẠO BẢNG
======================= */

-- Bảng nhân viên
CREATE TABLE tbNHANVIEN (
    IDNhanVien INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL,
    NgaySinh DATE NOT NULL,
    SoNha NVARCHAR(50) NOT NULL,
    TenDuong NVARCHAR(100) NOT NULL,
    QuanHuyen NVARCHAR(100) NOT NULL,
    TinhThanhPho NVARCHAR(100) NOT NULL,
    CCCD NVARCHAR(12) UNIQUE NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    SDT NVARCHAR(15) UNIQUE NOT NULL,
    NgayBatDauLamViec DATE NOT NULL
);

-- Bảng tài khoản
CREATE TABLE tbTAIKHOAN (
    IDTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL,
    MatKhau NVARCHAR(255) NOT NULL,
    Quyen NVARCHAR(50) NOT NULL,
    IDNhanVien INT UNIQUE,
    CONSTRAINT FK_TAIKHOAN_NHANVIEN FOREIGN KEY (IDNhanVien) REFERENCES tbNHANVIEN(IDNhanVien)
);

-- Bảng khách hàng
CREATE TABLE tbKHACHHANG (
    IDKhachHang INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL,
    CCCD NVARCHAR(12) UNIQUE NOT NULL,
    SDT NVARCHAR(15) UNIQUE NOT NULL,
    DiaChi NVARCHAR(255) NOT NULL
);

-- Bảng hóa đơn
CREATE TABLE tbHOADON (
    IDHoaDon INT IDENTITY(1,1) PRIMARY KEY,
    IDNhanVien INT NOT NULL,
    IDKhachHang INT NOT NULL,
    NgayTaoHoaDon DATE NOT NULL,
    PhuThu MONEY DEFAULT 0,
    TongTien MONEY NULL,
    KhachTra MONEY NULL,
    TienThua AS (KhachTra - TongTien),
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (IDNhanVien) REFERENCES tbNHANVIEN(IDNhanVien),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (IDKhachHang) REFERENCES tbKHACHHANG(IDKhachHang)
);

-- Bảng sản phẩm
CREATE TABLE tbSANPHAM (
    IDSanPham INT IDENTITY(1,1) PRIMARY KEY,
    TenSanPham NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(18,0) NOT NULL,
    SoLuongTon INT NOT NULL DEFAULT 0,
    SoLuongDaBan INT NOT NULL DEFAULT 0
);

-- Bảng chi tiết hóa đơn - sản phẩm
CREATE TABLE tbHOADONSANPHAM (
    IDHoaDon INT NOT NULL,
    IDSanPham INT NOT NULL,
    SoLuong INT NOT NULL,
    MoTa NVARCHAR(255),
    PRIMARY KEY (IDHoaDon, IDSanPham),
    CONSTRAINT FK_HoaDonSanPham_HoaDon FOREIGN KEY (IDHoaDon) REFERENCES tbHOADON(IDHoaDon),
    CONSTRAINT FK_HoaDonSanPham_SanPham FOREIGN KEY (IDSanPham) REFERENCES tbSANPHAM(IDSanPham)
);

-- Nhân viên
INSERT INTO tbNHANVIEN 
(HoTen, GioiTinh, NgaySinh, SoNha, TenDuong, QuanHuyen, TinhThanhPho, CCCD, Email, SDT, NgayBatDauLamViec)
VALUES
(N'ADMIN', N'Nam', '1990-01-15', N'25', N'Nguyễn Huệ', N'Quận 1', N'Hồ Chí Minh', 
 '111111111111', 'nguyenvana@example.com', '0911111111', '2020-05-01'),
(N'Trần Đặng Như Quỳnh', N'Nữ', '1992-07-20', N'56', N'Hai Bà Trưng', N'Quận 3', N'Hà Nội', 
 '222222222222', 'lethib@example.com', '0922222222', '2021-08-15'),
(N'Võ Thị Mỹ Thuận', N'Nữ', '1985-03-10', N'78', N'Điện Biên Phủ', N'Bình Thạnh', N'Đà Nẵng', 
 '333333333333', 'phamvanc@example.com', '0933333333', '2019-11-20'),
(N'Nguyễn Thị Cẩm Nguyên', N'Nữ', '1993-09-12', N'12', N'Lý Thường Kiệt', N'Hải Châu', N'Đà Nẵng',
 '444444444444', 'hoangthid@example.com', '0944444444', '2022-02-10'),
(N'Vũ Văn E', N'Nam', '1987-06-25', N'34', N'Nguyễn Văn Linh', N'Thanh Khê', N'Đà Nẵng',
 '555555555555', 'vuvane@example.com', '0955555555', '2021-07-01');
-- Tài khoản
INSERT INTO tbTAIKHOAN (TenDangNhap, MatKhau, Quyen, IDNhanVien)
VALUES
('admin', 'admin123', N'Admin', 1),
('user', 'user123', N'Nhân viên', 2);

-- Khách hàng
INSERT INTO tbKHACHHANG (HoTen, NgaySinh, GioiTinh, CCCD, SDT, DiaChi)
VALUES
(N'Võ Minh Trí', '1990-09-18', N'Nam', '012345678911', '0935123456', N'120 Lê Duẩn, Hải Châu, Đà Nẵng'),
(N'Lê Thị Hồng', '1988-04-25', N'Nữ', '098765432111', '0988654321', N'78 Nguyễn Hoàng, Thanh Khê, Đà Nẵng');

-- Sản phẩm
INSERT INTO tbSANPHAM (TenSanPham, DonGia, SoLuongTon, SoLuongDaBan)
VALUES
(N'Bàn gỗ sồi', 3500000, 20, 5),
(N'Ghế sofa da', 7800000, 10, 2),
(N'Tủ quần áo 3 cánh', 6200000, 15, 3),
(N'Bàn làm việc kèm ghế', 9800000, 10, 2),
(N'Tủ quần áo 2 cánh', 5500000, 12, 3),
(N'Kệ giày', 1200000, 15, 10),
(N'Kệ tivi hiện đại', 2800000, 25, 7),
(N'Bàn trà kính cường lực', 2500000, 12, 4),
(N'Kệ sách treo tường', 950000, 30, 12),
(N'Ghế gaming cao cấp', 4200000, 8, 3);

-- Hóa đơn
INSERT INTO tbHOADON (IDNhanVien, IDKhachHang, NgayTaoHoaDon, PhuThu, TongTien, KhachTra)
VALUES
(1, 1, '2024-01-15', 50000, 3550000, 3600000),
(2, 2, '2024-02-20', 0, 7800000, 8000000);

-- Chi tiết hóa đơn
INSERT INTO tbHOADONSANPHAM (IDHoaDon, IDSanPham, SoLuong, MoTa)
VALUES
(1, 1, 1, N'Mua 1 bàn gỗ'),
(1, 2, 2,N'Kệ 2 loại'),
(2, 2, 1, N'Mua 1 ghế sofa da');
SELECT IDNhanVien, HoTen, GioiTinh, NgaySinh,
       SoNha, TenDuong, QuanHuyen, TinhThanhPho,
       CCCD, Email, SDT, NgayBatDauLamViec
FROM tbNHANVIEN;