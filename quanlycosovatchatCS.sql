create database quanlycosovatchatcs
use  quanlycosovatchatcs



CREATE TABLE LoaiCoSoVatChat
(
    MaLoai varchar(30) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL UNIQUE
	
);
INSERT INTO LoaiCoSoVatChat (MaLoai, TenLoai)
VALUES
('LOAI001', N'Thiết bị điện tử'),
('LOAI002', N'Bàn ghế'),
('LOAI003', N'Thiết bị phòng học'),
('LOAI004', N'Thiết bị thể thao');


CREATE TABLE CoSoVatChat (
    Ma VARCHAR(30) PRIMARY KEY,
    Ten NVARCHAR(200) NOT NULL,
    MaLoai VARCHAR(30) NOT NULL,
    PhongKhuVuc NVARCHAR(200),
    SoLuong INT NOT NULL DEFAULT 0,
    TinhTrang NVARCHAR(100),

    NgayNhap DATE NOT NULL
        CONSTRAINT DF_CoSoVatChat_NgayNhap
        DEFAULT CAST(GETDATE() AS DATE),

    GhiChu NVARCHAR(500),

    CONSTRAINT FK_CoSoVatChat_LoaiCoSoVatChat
        FOREIGN KEY (MaLoai)
        REFERENCES LoaiCoSoVatChat(MaLoai)
);
INSERT INTO CoSoVatChat
    (Ma, Ten, MaLoai, PhongKhuVuc, SoLuong,
     TinhTrang, NgayNhap, GhiChu)
VALUES
(
    '20261022090000001',
    N'Máy tính Dell',
    (SELECT MaLoai FROM LoaiCoSoVatChat
     WHERE TenLoai = N'Thiết bị điện tử'),
    N'Phòng máy 1', 30, N'Tốt',
    '2026-09-01', N'Máy tính phục vụ thực hành'
),
(
    '20261022090000002',
    N'Máy chiếu Epson',
    (SELECT MaLoai FROM LoaiCoSoVatChat
     WHERE TenLoai = N'Thiết bị điện tử'),
    N'Phòng học A101', 5, N'Tốt',
    '2026-09-05', N'Dùng cho giảng dạy'
),
(
    '20261022090000003',
    N'Bàn học sinh',
    (SELECT MaLoai FROM LoaiCoSoVatChat
     WHERE TenLoai = N'Bàn ghế'),
    N'Phòng học A102', 40, N'Tốt',
    '2026-08-20', N'Bàn học hai chỗ ngồi'
),
(
    '20261022090000004',
    N'Ghế phòng học',
    (SELECT MaLoai FROM LoaiCoSoVatChat
     WHERE TenLoai = N'Bàn ghế'),
    N'Phòng học A102', 80, N'Tốt',
    '2026-08-20', N'Ghế nhựa'
);
     select *
     from cosovatchat
      select *
     from LoaiCoSoVatChat
     drop table cosovatchat
     drop table LoaiCoSoVatChat
     
     

    CREATE TABLE TaiKhoan
(
    MaTaiKhoan VARCHAR(10) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL
        CHECK (VaiTro IN ('Admin', 'User')),
    NgayTao DATETIME NOT NULL DEFAULT GETDATE()
);

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro)
VALUES
    (N'admin', N'12345', N'Admin'),
    (N'user', N'12345', N'User');

    CREATE TABLE TinhTrangCoSoVatChat
(
    MaTinhTrang VARCHAR(30) PRIMARY KEY,
    TenTinhTrang NVARCHAR(100) NOT NULL UNIQUE
);

INSERT INTO TinhTrangCoSoVatChat (MaTinhTrang, TenTinhTrang)
VALUES
('TT001', N'Tốt'),
('TT002', N'Hỏng'),
('TT003', N'Đang sửa chữa'),
('TT004', N'Thanh lý');

ALTER TABLE TaiKhoan
ADD Gmail NVARCHAR(100) NULL;
GO

-- Tạo ràng buộc không trùng Gmail (bỏ qua các dòng cũ đang để trống NULL)
CREATE UNIQUE INDEX UX_TaiKhoan_Gmail
ON TaiKhoan(Gmail)
WHERE Gmail IS NOT NULL;
GO
IF COL_LENGTH('TaiKhoan', 'Gmail') IS NULL
BEGIN
    ALTER TABLE TaiKhoan ADD Gmail NVARCHAR(100) NULL;
END
GO

CREATE TABLE YeuCauQuenMatKhau (
    MaYeuCau INT IDENTITY(1,1) PRIMARY KEY,
    MaTaiKhoan VARCHAR(10) NOT NULL,
    TenDangNhap NVARCHAR(50) NOT NULL,
    Gmail NVARCHAR(100) NOT NULL,
    NgayYeuCau DATETIME NOT NULL DEFAULT GETDATE(),
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Chờ duyệt'
);
GO
