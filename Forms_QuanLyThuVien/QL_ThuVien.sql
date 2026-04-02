------------------------------------------------------------
-- PHẦN 1: KHỞI TẠO VÀ LÀM SẠCH DATABASE
------------------------------------------------------------
USE master;
GO

-- Kiểm tra nếu DB đã tồn tại thì xóa đi tạo lại (Để chạy script được nhiều lần)
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'QL_THUVIEN')
BEGIN
    ALTER DATABASE QL_THUVIEN SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QL_THUVIEN;
END
GO

CREATE DATABASE QL_THUVIEN;
GO 

USE QL_THUVIEN;
GO

------------------------------------------------------------
-- PHẦN 1.1: ĐỊNH NGHĨA KIỂU BẢNG (CHO STORED PROCEDURE)
------------------------------------------------------------
-- Kiểu bảng để truyền danh sách sách mượn vào sp_MuonSach
IF TYPE_ID('ChiTietMuonTableType') IS NOT NULL DROP TYPE ChiTietMuonTableType;
GO
CREATE TYPE ChiTietMuonTableType AS TABLE (
    MASACH CHAR(5) NOT NULL,
    SOLUONG INT NOT NULL DEFAULT 1 -- Số lượng của từng đầu sách mượn
);
GO

------------------------------------------------------------
-- PHẦN 2: TẠO BẢNG (TABLES)
------------------------------------------------------------

-- 1. BANG THELOAI
CREATE TABLE THELOAI (
    MATL CHAR(5) PRIMARY KEY,
    TENTL NVARCHAR(100),
    MOTA NVARCHAR(255)
);

-- 2. BANG TACGIA
CREATE TABLE TACGIA (
    MATG CHAR(5) PRIMARY KEY,
    TENTG NVARCHAR(100),
    NAMSINH INT,
    QUOCTICH NVARCHAR(50)
);

-- 3. Bảng NHAXUATBAN
CREATE TABLE NHAXUATBAN (
    MANXB CHAR(5) PRIMARY KEY,
    TENNXB NVARCHAR(100),
    DIACHI NVARCHAR(200),
    SDT VARCHAR(15)
);

-- 4. BANG KHO
CREATE TABLE KHO (
    MAKHO CHAR(5) PRIMARY KEY,
    TENKHO NVARCHAR(100),
    VITRI NVARCHAR(100),
    SUCCHUA INT
);

-- 5. BANG SACH
CREATE TABLE SACH (
    MASACH CHAR(5) PRIMARY KEY,
    TENSACH NVARCHAR(200),
    NAMXB INT,
    GIA MONEY,
    SOLUONG INT,
    MATL CHAR(5),
    MATG CHAR(5),
    MANXB CHAR(5),
    MAKHO CHAR(5)
);

-- 6. Bảng NHANVIEN
CREATE TABLE NHANVIEN (
    MANV CHAR(5) PRIMARY KEY,
    HOTEN NVARCHAR(100),
    PHAI NVARCHAR(5),
    CHUCVU NVARCHAR(50) DEFAULT N'Nhân viên',
    NGAYVAOLAM DATE,
    LUONG MONEY,
    TAIKHOAN NVARCHAR(50) NULL,
    MATKHAU NVARCHAR(50) NULL 
);

-- 7. Bảng TAIKHOAN ADMIN
IF OBJECT_ID('TAIKHOAN', 'U') IS NULL
BEGIN
    CREATE TABLE TAIKHOAN (
        ID INT IDENTITY PRIMARY KEY,
        TaiKhoan NVARCHAR(50) UNIQUE NOT NULL,
        MatKhau  NVARCHAR(50) NOT NULL,
        HoTen    NVARCHAR(100) NOT NULL
    );
END

-- 8. BANG DOCGIA
CREATE TABLE DOCGIA (
    MADG CHAR(5) PRIMARY KEY,
    HOTEN NVARCHAR(100),
    NGAYSINH DATE,
    PHAI NVARCHAR(5) DEFAULT N'Nam',
    DIACHI NVARCHAR(200),
    SDT VARCHAR(15),
    EMAIL VARCHAR(100),
    NGAYDANGKY DATE DEFAULT GETDATE()
);

-- 9. BANG PHIEUMUON (ĐÃ SỬA: KHÔNG CÓ MASACH)
CREATE TABLE PHIEUMUON (
    MAPM CHAR(5) PRIMARY KEY,
    MADG CHAR(5),
    MANV CHAR(5),
    NGAYMUON DATE DEFAULT GETDATE(),
    HANTRA DATE,
    TONGSOLUONG INT DEFAULT 0 -- Tổng số lượng sách mượn trong phiếu
);

-- 10. BẢNG MỚI: CHITIET_PHIEUMUON
CREATE TABLE CHITIET_PHIEUMUON (
    MAPM CHAR(5),
    MASACH CHAR(5),
    SOLUONGMUON INT DEFAULT 1,
    GHICHU NVARCHAR(100),
    CONSTRAINT PK_CTPM PRIMARY KEY (MAPM, MASACH)
);

-- 11. BANG PHIEUTRA
CREATE TABLE PHIEUTRA (
    MAPT CHAR(5) PRIMARY KEY,
    MAPM CHAR(5),
    NGAYTRA DATE,
    TINHTRANG NVARCHAR(100) DEFAULT N'Bình thường'
);

-- 12. BANG PHIEUPHAT
CREATE TABLE PHIEUPHAT (
    MAPP CHAR(5) PRIMARY KEY,
    MAPT CHAR(5),
    LYDO NVARCHAR(255),
    TIENPHAT MONEY DEFAULT 0
);

-- 13. BẢNG HOADON (Giao dịch Mua bán sách)
CREATE TABLE HOADON (
    MAHD CHAR(5) PRIMARY KEY,
    NGAYLAP DATE DEFAULT GETDATE(),
    MADG CHAR(5),        
    MANV CHAR(5),        
    TONGTIEN MONEY
);

-- 14. BẢNG CHITIET_HOADON
CREATE TABLE CHITIET_HOADON (
    MAHD CHAR(5),
    MASACH CHAR(5),
    SOLUONG INT DEFAULT 1,
    DONGIA MONEY,
    THANHTIEN AS (SOLUONG * DONGIA) PERSISTED, 
    CONSTRAINT PK_CTHD PRIMARY KEY (MAHD, MASACH)
);

-- 15. BẢNG PHANHOI_HOTRO (Utility)
CREATE TABLE PHANHOI_HOTRO (
    MAPH INT IDENTITY(1,1) PRIMARY KEY,
    HOTEN NVARCHAR(100),
    EMAIL VARCHAR(100),
    NOIDUNG NVARCHAR(MAX) NOT NULL,
    NGAYGUI DATETIME DEFAULT GETDATE(),
    TRANGTHAI NVARCHAR(50) DEFAULT N'Chưa xử lý'
);
GO

------------------------------------------------------------
-- PHẦN 2.1: KHÓA NGOẠI (FOREIGN KEYS)
------------------------------------------------------------
ALTER TABLE SACH ADD 
    FOREIGN KEY (MATL) REFERENCES THELOAI(MATL),
    FOREIGN KEY (MATG) REFERENCES TACGIA(MATG),
    FOREIGN KEY (MANXB) REFERENCES NHAXUATBAN(MANXB),
    FOREIGN KEY (MAKHO) REFERENCES KHO(MAKHO);

-- KHÓA NGOẠI MỚI CHO PHIEUMUON
ALTER TABLE PHIEUMUON ADD 
    FOREIGN KEY (MADG) REFERENCES DOCGIA(MADG),
    FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV);

-- KHÓA NGOẠI CHO BẢNG CHI TIẾT
ALTER TABLE CHITIET_PHIEUMUON ADD 
    FOREIGN KEY (MAPM) REFERENCES PHIEUMUON(MAPM),
    FOREIGN KEY (MASACH) REFERENCES SACH(MASACH);

ALTER TABLE PHIEUTRA ADD 
    FOREIGN KEY (MAPM) REFERENCES PHIEUMUON(MAPM);
    
ALTER TABLE PHIEUPHAT ADD 
    FOREIGN KEY (MAPT) REFERENCES PHIEUTRA(MAPT);

ALTER TABLE HOADON ADD 
    FOREIGN KEY (MADG) REFERENCES DOCGIA(MADG),
    FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV);

ALTER TABLE CHITIET_HOADON ADD 
    FOREIGN KEY (MAHD) REFERENCES HOADON(MAHD),
    FOREIGN KEY (MASACH) REFERENCES SACH(MASACH);
GO

------------------------------------------------------------
-- PHẦN 3: RÀNG BUỘC (CONSTRAINTS)
------------------------------------------------------------
ALTER TABLE THELOAI ADD CONSTRAINT UQ_THELOAI_TENTL UNIQUE (TENTL), CONSTRAINT CK_THELOAI_MOTA CHECK (LEN(MOTA) > 0);
ALTER TABLE TACGIA ADD CONSTRAINT UQ_TACGIA_TENTG UNIQUE (TENTG), CONSTRAINT CK_TACGIA_NAMSINH CHECK (NAMSINH BETWEEN 1800 AND YEAR(GETDATE())), CONSTRAINT DF_TACGIA_QUOCTICH DEFAULT N'Việt Nam' FOR QUOCTICH;
ALTER TABLE NHAXUATBAN ADD CONSTRAINT UQ_NHAXUATBAN_TEN UNIQUE (TENNXB), CONSTRAINT UQ_NHAXUATBAN_SDT UNIQUE (SDT), CONSTRAINT CK_NHAXUATBAN_SDT CHECK (LEN(SDT) >= 8), CONSTRAINT DF_NHAXUATBAN_DIACHI DEFAULT N'Chưa cập nhật' FOR DIACHI;
ALTER TABLE KHO ADD CONSTRAINT UQ_KHO_TEN UNIQUE (TENKHO), CONSTRAINT CK_KHO_SUCCHUA CHECK (SUCCHUA > 0), CONSTRAINT DF_KHO_VITRI DEFAULT N'Chưa xác định' FOR VITRI;
ALTER TABLE SACH ADD CONSTRAINT CK_SACH_GIA CHECK (GIA >= 0), CONSTRAINT CK_SACH_SOLUONG CHECK (SOLUONG >= 0), CONSTRAINT CK_SACH_NAMXB CHECK (NAMXB BETWEEN 1800 AND YEAR(GETDATE())), CONSTRAINT UQ_SACH_TENNXB UNIQUE (TENSACH, MANXB), CONSTRAINT DF_SACH_SOLUONG DEFAULT 0 FOR SOLUONG;
ALTER TABLE DOCGIA ADD CONSTRAINT CK_DOCGIA_PHAI CHECK (PHAI IN (N'Nam', N'Nữ')), CONSTRAINT CK_DOCGIA_NGAYSINH CHECK (YEAR(NGAYSINH) <= YEAR(GETDATE()) - 10), CONSTRAINT UQ_DOCGIA_SDT UNIQUE (SDT), CONSTRAINT UQ_DOCGIA_EMAIL UNIQUE (EMAIL), CONSTRAINT DF_DOCGIA_PHAI DEFAULT N'Nam' FOR PHAI;
ALTER TABLE NHANVIEN ADD CONSTRAINT CK_NHANVIEN_PHAI CHECK (PHAI IN (N'Nam', N'Nữ')), CONSTRAINT CK_NHANVIEN_LUONG CHECK (LUONG > 0), CONSTRAINT UQ_NHANVIEN_HOTEN UNIQUE (HOTEN, NGAYVAOLAM), CONSTRAINT DF_NHANVIEN_CHUCVU DEFAULT N'Nhân viên' FOR CHUCVU;
ALTER TABLE PHIEUMUON ADD CONSTRAINT CK_PHIEUMUON_NGAY CHECK (NGAYMUON <= HANTRA);
ALTER TABLE PHIEUTRA ADD CONSTRAINT CK_PHIEUTRA_NGAY CHECK (NGAYTRA >= '2000-01-01');
ALTER TABLE PHIEUPHAT ADD CONSTRAINT CK_PHIEUPHAT_TIEN CHECK (TIENPHAT >= 0);
ALTER TABLE HOADON ADD CONSTRAINT CK_HOADON_TONGTIEN CHECK (TONGTIEN >= 0), CONSTRAINT UQ_HOADON UNIQUE (MADG, NGAYLAP);
ALTER TABLE CHITIET_HOADON ADD CONSTRAINT CK_CTHD_SOLUONG CHECK (SOLUONG > 0), CONSTRAINT CK_CTHD_DONGIA CHECK (DONGIA >= 0);
GO

------------------------------------------------------------
-- PHẦN 4: NHẬP DỮ LIỆU MẪU (INSERT DATA)
------------------------------------------------------------
INSERT INTO THELOAI VALUES
('TL001', N'Tiểu thuyết', N'Tác phẩm văn học hư cấu, có cốt truyện'),
('TL002', N'Khoa học', N'Sách nghiên cứu, khám phá khoa học'),
('TL003', N'Thiếu nhi', N'Dành cho trẻ em'),
('TL004', N'Lịch sử', N'Tư liệu và sự kiện lịch sử Việt Nam, thế giới'),
('TL005', N'Giáo trình', N'Sách phục vụ giảng dạy và học tập');

INSERT INTO TACGIA VALUES
('TG001', N'Nguyễn Nhật Ánh', 1955, N'Việt Nam'),
('TG002', N'Stephen Hawking', 1942, N'Anh'),
('TG003', N'J.K. Rowling', 1965, N'Anh'),
('TG004', N'Harper Lee', 1926, N'Mỹ'),
('TG005', N'Trần Văn Nam', 1980, N'Việt Nam');

INSERT INTO NHAXUATBAN VALUES
('NXB01', N'NXB Trẻ', N'161B Lý Chính Thắng, Q.3, TP.HCM', '02839316289'),
('NXB02', N'NXB Giáo Dục', N'81 Trần Hưng Đạo, Hà Nội', '02439438978'),
('NXB03', N'NXB Kim Đồng', N'55 Quang Trung, Hà Nội', '02438225566'),
('NXB04', N'NXB Khoa Học', N'24 Nguyễn Du, Hà Nội', '02438252288'),
('NXB05', N'NXB Văn Học', N'65 Nguyễn Du, Hà Nội', '02439432311');

INSERT INTO KHO VALUES
('K001', N'Kho Chính', N'Tầng trệt - Thư viện trung tâm', 5000),
('K002', N'Kho Phụ 1', N'Tầng 2 - Khu A', 2000),
('K003', N'Kho Sách Thiếu nhi', N'Tầng 1 - Khu B', 1500);

INSERT INTO SACH VALUES
('S001', N'Mắt Biếc', 1990, 85000, 30, 'TL001', 'TG001', 'NXB01', 'K001'),
('S002', N'Lược sử thời gian', 1988, 120000, 20, 'TL002', 'TG002', 'NXB04', 'K002'),
('S003', N'Harry Potter và Hòn đá Phù thủy', 1997, 95000, 25, 'TL003', 'TG003', 'NXB03', 'K003'),
('S004', N'Giết con chim nhại', 1960, 70000, 15, 'TL001', 'TG004', 'NXB05', 'K001'),
('S005', N'Cấu trúc dữ liệu và giải thuật', 2018, 110000, 10, 'TL005', 'TG005', 'NXB02', 'K002'),
('S011', N'Sách luyện thi CNTT', 2024, 95000, 10, 'TL005', 'TG005', 'NXB02', 'K001'),
('S012', N'Màu của nước', 2021, 120000, 25, 'TL001', 'TG005', 'NXB02', 'K001');

INSERT INTO DOCGIA(MADG, HOTEN, NGAYSINH, PHAI, DIACHI, SDT, EMAIL) VALUES
('DG001', N'Phan Mạnh Quỳnh', '2003-09-12', N'Nam', N'12 Trần Hưng Đạo, Q.1, TP.HCM', '0988777666', 'quynhphan@gmail.com'),
('DG002', N'Lê Thị Lan', '2001-03-22', N'Nữ', N'45 Nguyễn Thị Minh Khai, Q.3, TP.HCM', '0905123456', 'lanle@gmail.com'),
('DG003', N'Nguyễn Văn Hùng', '1999-05-10', N'Nam', N'25 Lê Lợi, TP.HCM', '0912456789', 'hungnguyen@gmail.com'),
('DG004', N'Trần Mai Anh', '2002-07-15', N'Nữ', N'78 Hai Bà Trưng, Q.1, TP.HCM', '0909988776', 'maianh@gmail.com'),
('DG005', N'Đỗ Quốc Tuấn', '2000-12-01', N'Nam', N'92 Lý Tự Trọng, Q.1, TP.HCM', '0977333444', 'tuando@gmail.com');

INSERT INTO NHANVIEN(MANV, HOTEN, PHAI, CHUCVU, NGAYVAOLAM, LUONG) VALUES
('NV001', N'Nguyễn Thị Hạnh', N'Nữ', N'Thủ thư', '2020-01-15', 9000000),
('NV002', N'Trần Văn Bình', N'Nam', N'Quản lý kho', '2019-06-10', 12000000),
('NV003', N'Lê Hoàng Nam', N'Nam', N'Nhân viên mượn trả', '2021-03-05', 8500000),
('NV004', N'Phạm Ngọc Anh', N'Nữ', N'Trợ lý thủ thư', '2022-09-20', 8000000),
('NV005', N'Nguyễn Văn Lợi', N'Nam', N'Kế toán', '2018-07-01', 10000000);

-- Thiết lập Tài khoản cho NV
UPDATE NHANVIEN SET TAIKHOAN = 'NV001TK', MATKHAU = '123' WHERE MANV = 'NV001';
UPDATE NHANVIEN SET TAIKHOAN = 'NV002TK', MATKHAU = '123' WHERE MANV = 'NV002';

-- Thêm tài khoản Admin
INSERT INTO TAIKHOAN(TaiKhoan, MatKhau, HoTen) VALUES ('admin', '123', N'Quản trị hệ thống');

-- Dữ liệu MƯỢN SÁCH (ĐÃ CHUYỂN SANG DẠNG 1-N)
INSERT INTO PHIEUMUON (MAPM, MADG, MANV, NGAYMUON, HANTRA, TONGSOLUONG) VALUES
('PM001', 'DG001', 'NV003', '2024-03-01', '2024-03-15', 1),
('PM002', 'DG002', 'NV001', '2024-03-05', '2024-03-20', 1),
('PM003', 'DG003', 'NV004', '2024-03-10', '2024-03-25', 1),
('PM004', 'DG004', 'NV002', '2024-04-01', '2024-04-15', 1),
('PM005', 'DG005', 'NV005', '2024-04-05', '2024-04-20', 1),
('PM006', 'DG001', 'NV003', '2024-04-10', '2024-04-25', 1),
('PM007', 'DG002', 'NV001', '2024-04-15', '2024-04-30', 1),
('PM008', 'DG003', 'NV002', '2024-05-01', '2024-05-16', 1),
('PM009', 'DG004', 'NV004', '2024-05-05', '2024-05-20', 1),
('PM010', 'DG005', 'NV005', '2024-05-10', '2024-05-25', 1);

-- Dữ liệu CHI TIẾT PHIẾU MƯỢN (1:1 như dữ liệu cũ)
INSERT INTO CHITIET_PHIEUMUON (MAPM, MASACH, SOLUONGMUON) VALUES
('PM001', 'S001', 1),
('PM002', 'S003', 1),
('PM003', 'S002', 1),
('PM004', 'S005', 1),
('PM005', 'S004', 1),
('PM006', 'S002', 1),
('PM007', 'S001', 1),
('PM008', 'S003', 1),
('PM009', 'S005', 1),
('PM010', 'S004', 1);

-- Dữ liệu PHIEUTRA (Giữ nguyên)
INSERT INTO PHIEUTRA VALUES
('PT001', 'PM001', '2024-03-14', N'Bình thường'),
('PT002', 'PM002', '2024-03-19', N'Rách nhẹ bìa'),
('PT003', 'PM003', '2024-03-24', N'Bình thường'),
('PT004', 'PM004', '2024-04-14', N'Bị ướt nhẹ'),
('PT005', 'PM005', '2024-04-19', N'Bình thường'),
('PT006', 'PM006', '2024-04-25', N'Trả trễ 1 ngày'),
('PT007', 'PM007', '2024-04-29', N'Bình thường'),
('PT008', 'PM008', '2024-05-15', N'Mất trang'),
('PT009', 'PM009', '2024-05-19', N'Bình thường'),
('PT010', 'PM010', '2024-05-24', N'Bình thường');

-- Dữ liệu PHIEUPHAT (Giữ nguyên)
INSERT INTO PHIEUPHAT VALUES
('PP001', 'PT002', N'Sách bị rách nhẹ bìa', 20000),
('PP002', 'PT004', N'Sách bị ướt nhẹ', 30000),
('PP003', 'PT006', N'Trả sách trễ hạn', 15000),
('PP004', 'PT008', N'Sách mất trang', 50000);

-- Dữ liệu HOADON & CTHD (Giữ nguyên)
INSERT INTO HOADON VALUES
('HD001', '2024-03-01', 'DG001', 'NV003', 255000),
('HD002', '2024-04-15', 'DG002', 'NV001', 190000),
('HD003', '2024-05-20', 'DG004', 'NV005', 85000),
('HD004', '2024-06-02', 'DG003', 'NV002', 275000),
('HD005', '2024-06-25', 'DG005', 'NV004', 95000),
('HD006', '2024-07-10', 'DG001', 'NV003', 350000),
('HD007', '2024-08-01', 'DG002', 'NV005', 180000),
('HD008', '2024-09-14', 'DG004', 'NV001', 275000),
('HD009', '2024-10-05', 'DG005', 'NV002', 300000),
('HD010', '2024-11-11', 'DG003', 'NV004', 355000);

INSERT INTO CHITIET_HOADON (MAHD, MASACH, SOLUONG, DONGIA) VALUES
('HD001', 'S001', 2, 85000),
('HD001', 'S004', 1, 85000),
('HD002', 'S003', 2, 95000),
('HD003', 'S005', 1, 85000),
('HD004', 'S001', 1, 85000),
('HD004', 'S002', 1, 120000),
('HD004', 'S004', 1, 70000),
('HD005', 'S003', 1, 95000),
('HD006', 'S002', 2, 120000),
('HD006', 'S005', 1, 110000),
('HD007', 'S001', 1, 85000),
('HD007', 'S003', 1, 95000),
('HD008', 'S002', 1, 120000),
('HD008', 'S004', 1, 70000),
('HD008', 'S005', 1, 85000),
('HD009', 'S003', 2, 95000),
('HD009', 'S005', 1, 110000),
('HD010', 'S001', 2, 85000),
('HD010', 'S002', 1, 120000),
('HD010', 'S004', 1, 70000),
('HD010', 'S005', 1, 110000);
GO

------------------------------------------------------------
-- PHẦN 5: FUNCTION & TRIGGER NGHIỆP VỤ CỐT LÕI
------------------------------------------------------------

-- FUNCTION: fn_TongTienPhat (Không thay đổi, vẫn dựa trên MAPM trong PHIEUMUON)
IF OBJECT_ID('fn_TongTienPhat', 'FN') IS NOT NULL DROP FUNCTION fn_TongTienPhat;
GO
CREATE FUNCTION fn_TongTienPhat(@MADG CHAR(5))
RETURNS MONEY
AS
BEGIN
    RETURN (
        SELECT SUM(TIENPHAT)
        FROM PHIEUPHAT P
        JOIN PHIEUTRA T ON P.MAPT = T.MAPT
        JOIN PHIEUMUON M ON T.MAPM = M.MAPM
        WHERE M.MADG = @MADG
    );
END;
GO

-- FUNCTION: fn_TongTienTheoDocGia (Không thay đổi)
IF OBJECT_ID('fn_TongTienTheoDocGia', 'FN') IS NOT NULL DROP FUNCTION fn_TongTienTheoDocGia;
GO
CREATE FUNCTION fn_TongTienTheoDocGia(@MADG CHAR(5))
RETURNS MONEY
AS
BEGIN
    DECLARE @Tong MONEY;
    SELECT @Tong = SUM(TONGTIEN) FROM HOADON WHERE MADG = @MADG;
    RETURN ISNULL(@Tong, 0);
END;
GO

-- FUNCTION: FN_TongTienHoaDon_Vuong (Không thay đổi)
IF OBJECT_ID('FN_TongTienHoaDon_Vuong', 'FN') IS NOT NULL DROP FUNCTION FN_TongTienHoaDon_Vuong;
GO
CREATE FUNCTION FN_TongTienHoaDon_Vuong (@MAHD CHAR(5))
RETURNS MONEY
AS
BEGIN
    DECLARE @Tong MONEY;
    SELECT @Tong = SUM(THANHTIEN) FROM CHITIET_HOADON WHERE MAHD = @MAHD;
    RETURN ISNULL(@Tong, 0);
END;
GO

-- TRIGGER: trg_TraSach (ĐÃ SỬA: Tăng số lượng theo SOLUONGMUON trong CHITIET_PHIEUMUON)
IF OBJECT_ID('trg_TraSach', 'TR') IS NOT NULL DROP TRIGGER trg_TraSach;
GO
CREATE TRIGGER trg_TraSach
ON PHIEUTRA
AFTER INSERT
AS
BEGIN
    UPDATE s
    SET s.SOLUONG = s.SOLUONG + c.SOLUONGMUON
    FROM SACH s
    JOIN CHITIET_PHIEUMUON c ON s.MASACH = c.MASACH
    JOIN INSERTED i ON c.MAPM = i.MAPM; -- Liên kết PHIEUTRA -> PHIEUMUON -> CHITIET_PHIEUMUON -> SACH
END;
GO

-- TRIGGER: TRG_GiamSoLuongSach_Vuong (Không thay đổi)
IF OBJECT_ID('TRG_GiamSoLuongSach_Vuong', 'TR') IS NOT NULL DROP TRIGGER TRG_GiamSoLuongSach_Vuong;
GO
CREATE TRIGGER TRG_GiamSoLuongSach_Vuong
ON CHITIET_HOADON
AFTER INSERT
AS
BEGIN
    UPDATE s SET s.SOLUONG = s.SOLUONG - i.SOLUONG
    FROM SACH s JOIN INSERTED i ON s.MASACH = i.MASACH;
END;
GO

-- TRIGGER: trg_KhongXoaSachDaBan (ĐÃ SỬA: Kiểm tra CHITIET_PHIEUMUON thay vì PHIEUMUON)
IF OBJECT_ID('trg_KhongXoaSachDaBan', 'TR') IS NOT NULL DROP TRIGGER trg_KhongXoaSachDaBan;
GO
CREATE TRIGGER trg_KhongXoaSachDaBan
ON SACH
INSTEAD OF DELETE
AS
BEGIN
    -- Kiểm tra HOADON
    IF EXISTS (SELECT 1 FROM CHITIET_HOADON c JOIN DELETED d ON c.MASACH = d.MASACH)
    BEGIN
        RAISERROR(N'Không thể xóa sách vì đã có trong hóa đơn bán/giao dịch liên quan!', 16, 1);
        RETURN;
    END
    -- Kiểm tra PHIEUMUON (thông qua Chi tiết)
    IF EXISTS (SELECT 1 FROM CHITIET_PHIEUMUON c JOIN DELETED d ON c.MASACH = d.MASACH)
    BEGIN
        RAISERROR(N'Không thể xóa sách vì đã có trong lịch sử mượn trả!', 16, 1);
        RETURN;
    END
    
    -- Nếu không có ràng buộc, tiến hành xóa
    DELETE FROM SACH WHERE MASACH IN (SELECT MASACH FROM DELETED);
END;
GO

------------------------------------------------------------
-- PHẦN 6: BUSINESS LOGIC CORE (MƯỢN/TRẢ SÁCH)
------------------------------------------------------------

-- PROCEDURE: sp_MuonSach (ĐÃ SỬA: Nhận Table-Valued Parameter cho nhiều sách)
IF OBJECT_ID('dbo.sp_MuonSach', 'P') IS NOT NULL DROP PROC dbo.sp_MuonSach;
GO
CREATE PROC dbo.sp_MuonSach
    @MaPM CHAR(5),
    @MaDG CHAR(5),
    @MaNV CHAR(5),
    @NgayMuon DATE,
    @HanTra DATE,
    @ChiTietMuon ChiTietMuonTableType READONLY -- Danh sách sách mượn
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM PHIEUMUON WHERE MAPM = @MaPM)
    BEGIN
        RAISERROR(N'Mã phiếu mượn đã tồn tại.', 16, 1);
        RETURN;
    END
    
    -- Kiểm tra tồn kho cho TẤT CẢ sách trong chi tiết
    IF EXISTS (
        SELECT 1
        FROM @ChiTietMuon ct
        JOIN SACH s ON ct.MASACH = s.MASACH
        WHERE s.SOLUONG < ct.SOLUONG
    )
    BEGIN
        RAISERROR(N'Một hoặc nhiều sách trong danh sách không đủ số lượng trong kho.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION
        
        -- 1. Thêm Phiếu Mượn (Chỉ thông tin chung)
        INSERT INTO PHIEUMUON (MAPM, MADG, MANV, NGAYMUON, HANTRA, TONGSOLUONG)
        VALUES (@MaPM, @MaDG, @MaNV, @NgayMuon, @HanTra, (SELECT SUM(SOLUONG) FROM @ChiTietMuon));

        -- 2. Thêm Chi tiết Phiếu Mượn
        INSERT INTO CHITIET_PHIEUMUON (MAPM, MASACH, SOLUONGMUON)
        SELECT @MaPM, MASACH, SOLUONG
        FROM @ChiTietMuon;

        -- 3. Giảm số lượng sách trong kho
        UPDATE s
        SET s.SOLUONG = s.SOLUONG - ct.SOLUONG
        FROM SACH s
        JOIN @ChiTietMuon ct ON s.MASACH = ct.MASACH;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW; 
    END CATCH
END;
GO

-- PROCEDURE: sp_TraSach (ĐÃ SỬA: Loại bỏ tham chiếu MASACH từ PHIEUMUON)
IF OBJECT_ID('dbo.sp_TraSach', 'P') IS NOT NULL DROP PROC dbo.sp_TraSach;
GO
CREATE PROC dbo.sp_TraSach
    @MaPM CHAR(5),
    @NgayTra DATE,
    @TinhTrang NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @HanTra DATE;
    DECLARE @MaPT CHAR(5);
    DECLARE @TienPhat MONEY = 0;
    DECLARE @LyDo NVARCHAR(255) = N'';
    
    SELECT @HanTra = HANTRA FROM PHIEUMUON WHERE MAPM = @MaPM;
    
    IF @HanTra IS NULL
    BEGIN
        RAISERROR(N'Mã phiếu mượn không tồn tại.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM PHIEUTRA WHERE MAPM = @MaPM)
    BEGIN
        RAISERROR(N'Phiếu mượn này đã được trả trước đó.', 16, 1);
        RETURN;
    END

    -- Sinh mã PT mới
    SET @MaPT = 'PT' + RIGHT('000' + CAST(ISNULL((SELECT MAX(CAST(SUBSTRING(MAPT, 3, 3) AS INT)) FROM PHIEUTRA), 0) + 1 AS VARCHAR), 3);
    
    BEGIN TRY
        BEGIN TRANSACTION
        
        -- 1. Thêm Phiếu Trả (Trigger trg_TraSach sẽ tự động tăng số lượng sách)
        INSERT INTO PHIEUTRA (MAPT, MAPM, NGAYTRA, TINHTRANG)
        VALUES (@MaPT, @MaPM, @NgayTra, @TinhTrang);

        -- 2. Xử lý phạt (nếu có)
        
        -- Tính phạt trễ hạn (5000 VND/ngày)
        IF @NgayTra > @HanTra
        BEGIN
            DECLARE @SoNgayTre INT = DATEDIFF(DAY, @HanTra, @NgayTra);
            SET @TienPhat = @TienPhat + @SoNgayTre * 5000;
            SET @LyDo = N'Trễ hạn ' + CAST(@SoNgayTre AS NVARCHAR) + N' ngày.';
        END
        
        -- Phạt hỏng/mất sách
        IF @TinhTrang <> N'Bình thường' AND @TinhTrang NOT LIKE N'Trả trễ%'
        BEGIN
            -- Logic phạt cứng (có thể điều chỉnh)
            IF @TinhTrang = N'Mất sách' SET @TienPhat = @TienPhat + 200000;
            ELSE IF @TinhTrang LIKE N'Rách nát' SET @TienPhat = @TienPhat + 150000;
            ELSE SET @TienPhat = @TienPhat + 50000;
            
            IF @LyDo = N'' SET @LyDo = N'Hỏng hóc: ' + @TinhTrang;
            ELSE SET @LyDo = @LyDo + N'. Hỏng hóc: ' + @TinhTrang;
        END
        
        -- 3. Thêm Phiếu Phạt nếu có phạt
        IF @TienPhat > 0
        BEGIN
            DECLARE @MaPP CHAR(5) = 'PP' + RIGHT('000' + CAST(ISNULL((SELECT MAX(CAST(SUBSTRING(MAPP, 3, 3) AS INT)) FROM PHIEUPHAT), 0) + 1 AS VARCHAR), 3);
            INSERT INTO PHIEUPHAT (MAPP, MAPT, LYDO, TIENPHAT)
            VALUES (@MaPP, @MaPT, @LyDo, @TienPhat);
        END

        -- 4. Cập nhật lại tổng tiền phạt cho Phiếu Trả (Tùy chọn)
        -- UPDATE PHIEUTRA SET TONGTIENPHAT = @TienPhat WHERE MAPT = @MaPT; -- Nếu có cột này
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- PROCEDURE: sp_HoanTacTraSach (ĐÃ SỬA: Hoàn tác tồn kho dựa trên CHITIET_PHIEUMUON)
IF OBJECT_ID('dbo.sp_HoanTacTraSach', 'P') IS NOT NULL DROP PROC dbo.sp_HoanTacTraSach;
GO
CREATE PROC dbo.sp_HoanTacTraSach
    @MaPM CHAR(5)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MaPT CHAR(5) = (SELECT MAPT FROM PHIEUTRA WHERE MAPM = @MaPM);
    
    IF @MaPT IS NULL
    BEGIN
        RAISERROR(N'Phiếu mượn này chưa được trả nên không thể hoàn tác.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION
        
        -- 1. Lấy chi tiết sách đã mượn (để hoàn tác tồn kho)
        DECLARE @ChiTietHoanTac TABLE (MASACH CHAR(5), SOLUONG INT);
        INSERT INTO @ChiTietHoanTac (MASACH, SOLUONG)
        SELECT MASACH, SOLUONGMUON FROM CHITIET_PHIEUMUON WHERE MAPM = @MaPM;

        -- 2. Xóa các Phiếu Phạt liên quan
        DELETE FROM PHIEUPHAT WHERE MAPT = @MaPT;

        -- 3. Xóa Phiếu Trả
        DELETE FROM PHIEUTRA WHERE MAPT = @MaPT;

        -- 4. Hoàn tác tăng số lượng sách (giảm lại tồn kho theo chi tiết)
        UPDATE s
        SET s.SOLUONG = s.SOLUONG - ct.SOLUONG
        FROM SACH s
        JOIN @ChiTietHoanTac ct ON s.MASACH = ct.MASACH;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

------------------------------------------------------------
-- PHẦN 7: STORED PROCEDURE CHÍNH (CRUD DANH MỤC & LỊCH SỬ)
------------------------------------------------------------
-- sp_PhieuMuon_SelectAll (ĐÃ SỬA: Hiển thị tổng số sách mượn)
IF OBJECT_ID('dbo.sp_PhieuMuon_SelectAll', 'P') IS NOT NULL DROP PROC dbo.sp_PhieuMuon_SelectAll;
GO
CREATE PROC dbo.sp_PhieuMuon_SelectAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  PM.MAPM, PM.NGAYMUON, PM.HANTRA, PM.TONGSOLUONG AS TongSachMuon,
            DG.HOTEN AS TenDocGia, NV.HOTEN AS TenNhanVien
    FROM PHIEUMUON PM
    JOIN DOCGIA DG ON PM.MADG = DG.MADG
    JOIN NHANVIEN NV ON PM.MANV = NV.MANV
    ORDER BY PM.NGAYMUON DESC;
END;
GO

-- sp_PhieuTra_SelectAll (ĐÃ SỬA: Hiển thị tổng số sách mượn)
IF OBJECT_ID('dbo.sp_PhieuTra_SelectAll', 'P') IS NOT NULL DROP PROC dbo.sp_PhieuTra_SelectAll;
GO
CREATE PROC dbo.sp_PhieuTra_SelectAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  PT.MAPT, PM.MAPM, PT.NGAYTRA, PT.TINHTRANG, PM.TONGSOLUONG AS TongSachMuon,
            DG.HOTEN AS TenDocGia
    FROM PHIEUTRA PT
    JOIN PHIEUMUON PM ON PT.MAPM = PM.MAPM
    JOIN DOCGIA DG ON PM.MADG = DG.MADG
    ORDER BY PT.NGAYTRA DESC;
END;
GO

-- Bổ sung SP để lấy Chi tiết Phiếu Mượn (cho ứng dụng hiển thị)
IF OBJECT_ID('dbo.sp_ChiTietPhieuMuon_SelectByMaPM', 'P') IS NOT NULL DROP PROC dbo.sp_ChiTietPhieuMuon_SelectByMaPM;
GO
CREATE PROC dbo.sp_ChiTietPhieuMuon_SelectByMaPM
    @MaPM CHAR(5)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CT.MASACH, S.TENSACH, CT.SOLUONGMUON, CT.GHICHU
    FROM CHITIET_PHIEUMUON CT
    JOIN SACH S ON CT.MASACH = S.MASACH
    WHERE CT.MAPM = @MaPM;
END;
GO


-- *******************************************************************
-- CÁC PROCEDURES/TRIGGERS CÒN LẠI (GIỮ NGUYÊN)
-- *******************************************************************

-- NHANVIEN (Employee) --------------------------------------
IF OBJECT_ID('dbo.sp_NhanVien_SelectAll', 'P') IS NOT NULL DROP PROC dbo.sp_NhanVien_SelectAll;
GO
CREATE PROC dbo.sp_NhanVien_SelectAll AS
BEGIN
    SELECT MANV, HOTEN, PHAI, CHUCVU, NGAYVAOLAM, LUONG, TAIKHOAN, MATKHAU
    FROM NHANVIEN ORDER BY MANV;
END;
GO
IF OBJECT_ID('dbo.sp_NhanVien_Insert', 'P') IS NOT NULL DROP PROC dbo.sp_NhanVien_Insert;
GO
CREATE PROC dbo.sp_NhanVien_Insert (@MANV CHAR(5), @HOTEN NVARCHAR(100), @PHAI NVARCHAR(5), @CHUCVU NVARCHAR(50), @NGAYVAOLAM DATE, @LUONG MONEY) AS
BEGIN
    INSERT INTO NHANVIEN(MANV, HOTEN, PHAI, CHUCVU, NGAYVAOLAM, LUONG)
    VALUES (@MANV, @HOTEN, @PHAI, @CHUCVU, @NGAYVAOLAM, @LUONG);
END;
GO
IF OBJECT_ID('dbo.sp_NhanVien_Update', 'P') IS NOT NULL DROP PROC dbo.sp_NhanVien_Update;
GO
CREATE PROC dbo.sp_NhanVien_Update (@MANV CHAR(5), @HOTEN NVARCHAR(100), @PHAI NVARCHAR(5), @CHUCVU NVARCHAR(50), @NGAYVAOLAM DATE, @LUONG MONEY) AS
BEGIN
    UPDATE NHANVIEN SET HOTEN = @HOTEN, PHAI = @PHAI, CHUCVU = @CHUCVU, NGAYVAOLAM = @NGAYVAOLAM, LUONG = @LUONG
    WHERE MANV = @MANV;
END;
GO
IF OBJECT_ID('dbo.sp_NhanVien_Delete', 'P') IS NOT NULL DROP PROC dbo.sp_NhanVien_Delete;
GO
CREATE PROC dbo.sp_NhanVien_Delete (@MANV CHAR(5)) AS
BEGIN
    DELETE FROM NHANVIEN WHERE MANV = @MANV;
END;
GO
IF OBJECT_ID('dbo.sp_NhanVien_TimKiem', 'P') IS NOT NULL DROP PROC dbo.sp_NhanVien_TimKiem;
GO
CREATE PROC dbo.sp_NhanVien_TimKiem (@Option INT, @Keyword NVARCHAR(100)) AS
BEGIN
    DECLARE @SearchKeyword NVARCHAR(102) = N'%' + @Keyword + N'%';
    IF @Option = 1 SELECT MANV, HOTEN, PHAI, CHUCVU, NGAYVAOLAM, LUONG FROM NHANVIEN WHERE LTRIM(RTRIM(MANV)) LIKE @SearchKeyword ORDER BY MANV;
    ELSE IF @Option = 2 SELECT MANV, HOTEN, PHAI, CHUCVU, NGAYVAOLAM, LUONG FROM NHANVIEN WHERE HOTEN LIKE @SearchKeyword ORDER BY HOTEN;
    ELSE EXEC sp_NhanVien_SelectAll;
END;
GO

-- DOCGIA (Reader) -------------------------------------------
IF OBJECT_ID('dbo.sp_DocGia_SelectAll', 'P') IS NOT NULL DROP PROC dbo.sp_DocGia_SelectAll;
GO
CREATE PROC dbo.sp_DocGia_SelectAll AS
BEGIN
    SELECT MADG, HOTEN, NGAYSINH, PHAI, DIACHI, SDT, EMAIL, NGAYDANGKY
    FROM DOCGIA ORDER BY MADG;
END;
GO
IF OBJECT_ID('dbo.sp_DocGia_Insert', 'P') IS NOT NULL DROP PROC dbo.sp_DocGia_Insert;
GO
CREATE PROC dbo.sp_DocGia_Insert (@MaDG CHAR(5), @HoTen NVARCHAR(100), @NgaySinh DATE, @Phai NVARCHAR(5), @DiaChi NVARCHAR(200), @SDT VARCHAR(15), @Email VARCHAR(100)) AS
BEGIN
    INSERT INTO DOCGIA(MADG, HOTEN, NGAYSINH, PHAI, DIACHI, SDT, EMAIL)
    VALUES (@MaDG, @HoTen, @NgaySinh, @Phai, @DiaChi, @SDT, @Email);
END;
GO
IF OBJECT_ID('dbo.sp_DocGia_Update', 'P') IS NOT NULL DROP PROC dbo.sp_DocGia_Update;
GO
CREATE PROC dbo.sp_DocGia_Update (@MaDG CHAR(5), @HoTen NVARCHAR(100), @NgaySinh DATE, @Phai NVARCHAR(5), @DiaChi NVARCHAR(200), @SDT VARCHAR(15), @Email VARCHAR(100)) AS
BEGIN
    UPDATE DOCGIA SET HOTEN = @HoTen, NGAYSINH = @NgaySinh, PHAI = @Phai, DIACHI = @DiaChi, SDT = @SDT, EMAIL = @Email
    WHERE MADG = @MaDG;
END;
GO
IF OBJECT_ID('dbo.sp_DocGia_Delete', 'P') IS NOT NULL DROP PROC dbo.sp_DocGia_Delete;
GO
CREATE PROCEDURE dbo.sp_DocGia_Delete (@MaDG CHAR(5)) AS
BEGIN
    DELETE FROM DOCGIA WHERE MADG = @MaDG;
END;
GO

-- SACH (Book/Document) --------------------------------------
IF OBJECT_ID('dbo.sp_Sach_SelectAll', 'P') IS NOT NULL DROP PROC dbo.sp_Sach_SelectAll;
GO
CREATE PROC dbo.sp_Sach_SelectAll AS
BEGIN
    SELECT MASACH, TENSACH, NAMXB, GIA, SOLUONG, MATL, MATG, MANXB, MAKHO
    FROM SACH ORDER BY MASACH;
END;
GO
IF OBJECT_ID('dbo.sp_Sach_Insert', 'P') IS NOT NULL DROP PROC dbo.sp_Sach_Insert;
GO
CREATE PROC dbo.sp_Sach_Insert (@MaSach CHAR(5), @TenSach NVARCHAR(200), @NamXB INT, @Gia MONEY, @SoLuong INT, @MaTL CHAR(5), @MaTG CHAR(5), @MaNXB CHAR(5), @MaKho CHAR(5)) AS
BEGIN
    INSERT INTO SACH(MASACH, TENSACH, NAMXB, GIA, SOLUONG, MATL, MATG, MANXB, MAKHO)
    VALUES (@MaSach, @TenSach, @NamXB, @Gia, @SoLuong, @MaTL, @MaTG, @MaNXB, @MaKho);
END;
GO
IF OBJECT_ID('dbo.sp_Sach_Update', 'P') IS NOT NULL DROP PROC dbo.sp_Sach_Update;
GO
CREATE PROC dbo.sp_Sach_Update (@MaSach CHAR(5), @TenSach NVARCHAR(200), @NamXB INT, @Gia MONEY, @SoLuong INT, @MaTL CHAR(5), @MaTG CHAR(5), @MaNXB CHAR(5), @MaKho CHAR(5)) AS
BEGIN
    UPDATE SACH SET TENSACH = @TenSach, NAMXB = @NamXB, GIA = @Gia, SOLUONG = @SoLuong, MATL = @MaTL, MATG = @MaTG, MANXB = @MaNXB, MAKHO = @MaKho
    WHERE MASACH = @MaSach;
END;
GO
IF OBJECT_ID('dbo.sp_Sach_Delete', 'P') IS NOT NULL DROP PROC dbo.sp_Sach_Delete;
GO
CREATE PROC dbo.sp_Sach_Delete (@MaSach CHAR(5)) AS
BEGIN
    DELETE FROM SACH WHERE MASACH = @MaSach; -- Bị chặn bởi trg_KhongXoaSachDaBan
END;
GO
IF OBJECT_ID('dbo.sp_Sach_TimKiem', 'P') IS NOT NULL DROP PROC dbo.sp_Sach_TimKiem;
GO
CREATE PROC dbo.sp_Sach_TimKiem (@Option INT, @Keyword NVARCHAR(200)) AS
BEGIN
    DECLARE @SearchKeyword NVARCHAR(202) = N'%' + @Keyword + N'%';
    IF @Option = 1 SELECT MASACH, TENSACH, NAMXB, GIA, SOLUONG, MATL, MATG, MANXB, MAKHO FROM SACH WHERE LTRIM(RTRIM(MASACH)) LIKE @SearchKeyword ORDER BY MASACH;
    ELSE IF @Option = 2 SELECT MASACH, TENSACH, NAMXB, GIA, SOLUONG, MATL, MATG, MANXB, MAKHO FROM SACH WHERE TENSACH LIKE @SearchKeyword ORDER BY TENSACH;
    ELSE EXEC sp_Sach_SelectAll; 
END;
GO

-- THELOAI (Category) ----------------------------------------
IF OBJECT_ID('dbo.sp_TheLoai_SelectAll', 'P') IS NOT NULL DROP PROC dbo.sp_TheLoai_SelectAll;
GO
CREATE PROC dbo.sp_TheLoai_SelectAll AS
BEGIN
    SELECT MATL, TENTL, MOTA FROM THELOAI ORDER BY MATL;
END;
GO
IF OBJECT_ID('dbo.sp_TheLoai_Insert', 'P') IS NOT NULL DROP PROC dbo.sp_TheLoai_Insert;
GO
CREATE PROC dbo.sp_TheLoai_Insert (@MaTL CHAR(5), @TenTL NVARCHAR(100), @MoTa NVARCHAR(255)) AS
BEGIN
    IF EXISTS (SELECT 1 FROM THELOAI WHERE MATL = @MaTL) BEGIN RAISERROR(N'Mã thể loại đã tồn tại.', 16, 1); RETURN; END
    INSERT INTO THELOAI(MATL, TENTL, MOTA) VALUES (@MaTL, @TenTL, @MoTa);
END;
GO
IF OBJECT_ID('dbo.sp_TheLoai_Update', 'P') IS NOT NULL DROP PROC dbo.sp_TheLoai_Update;
GO
CREATE PROC dbo.sp_TheLoai_Update (@MaTL CHAR(5), @TenTL NVARCHAR(100), @MoTa NVARCHAR(255)) AS
BEGIN
    UPDATE THELOAI SET TENTL = @TenTL, MOTA = @MoTa WHERE MATL = @MaTL;
END;
GO
IF OBJECT_ID('dbo.sp_TheLoai_Delete', 'P') IS NOT NULL DROP PROC dbo.sp_TheLoai_Delete;
GO
CREATE PROC dbo.sp_TheLoai_Delete (@MaTL CHAR(5)) AS
BEGIN
    DELETE FROM THELOAI WHERE MATL = @MaTL; -- Bị chặn bởi Foreign Key nếu có sách
END;
GO

-- TACGIA (Author) -------------------------------------------
IF OBJECT_ID('dbo.sp_TacGia_SelectAll', 'P') IS NOT NULL DROP PROC dbo.sp_TacGia_SelectAll;
GO
CREATE PROC dbo.sp_TacGia_SelectAll AS
BEGIN
    SELECT MATG, TENTG, NAMSINH, QUOCTICH FROM TACGIA ORDER BY MATG;
END;
GO
IF OBJECT_ID('dbo.sp_TacGia_Insert', 'P') IS NOT NULL DROP PROC dbo.sp_TacGia_Insert;
GO
CREATE PROC dbo.sp_TacGia_Insert (@MaTG CHAR(5), @TenTG NVARCHAR(100), @NamSinh INT, @QuocTich NVARCHAR(50)) AS
BEGIN
    IF EXISTS (SELECT 1 FROM TACGIA WHERE MATG = @MaTG) BEGIN RAISERROR(N'Mã tác giả đã tồn tại.', 16, 1); RETURN; END
    INSERT INTO TACGIA(MATG, TENTG, NAMSINH, QUOCTICH) VALUES (@MaTG, @TenTG, @NamSinh, @QuocTich);
END;
GO
IF OBJECT_ID('dbo.sp_TacGia_Update', 'P') IS NOT NULL DROP PROC dbo.sp_TacGia_Update;
GO
CREATE PROC dbo.sp_TacGia_Update (@MaTG CHAR(5), @TenTG NVARCHAR(100), @NamSinh INT, @QuocTich NVARCHAR(50)) AS
BEGIN
    UPDATE TACGIA SET TENTG = @TenTG, NAMSINH = @NamSinh, QUOCTICH = @QuocTich WHERE MATG = @MaTG;
END;
GO
IF OBJECT_ID('dbo.sp_TacGia_Delete', 'P') IS NOT NULL DROP PROC dbo.sp_TacGia_Delete;
GO
CREATE PROC dbo.sp_TacGia_Delete (@MaTG CHAR(5)) AS
BEGIN
    DELETE FROM TACGIA WHERE MATG = @MaTG; -- Bị chặn bởi Foreign Key nếu có sách
END;
GO

-- NHAXUATBAN (Publisher) -----------------------------------
IF OBJECT_ID('dbo.sp_NhaXuatBan_SelectAll', 'P') IS NOT NULL DROP PROC dbo.sp_NhaXuatBan_SelectAll;
GO
CREATE PROC dbo.sp_NhaXuatBan_SelectAll AS
BEGIN
    SELECT MANXB, TENNXB, DIACHI, SDT FROM NHAXUATBAN ORDER BY MANXB;
END;
GO
IF OBJECT_ID('dbo.sp_NhaXuatBan_Insert', 'P') IS NOT NULL DROP PROC dbo.sp_NhaXuatBan_Insert;
GO
CREATE PROC dbo.sp_NhaXuatBan_Insert (@MaNXB CHAR(5), @TenNXB NVARCHAR(100), @DiaChi NVARCHAR(200), @DienThoai VARCHAR(15)) AS
BEGIN
    IF EXISTS (SELECT 1 FROM NHAXUATBAN WHERE MANXB = @MaNXB) BEGIN RAISERROR(N'Mã Nhà Xuất Bản đã tồn tại.', 16, 1); RETURN; END
    INSERT INTO NHAXUATBAN(MANXB, TENNXB, DIACHI, SDT) VALUES (@MaNXB, @TenNXB, @DiaChi, @DienThoai);
END;
GO
IF OBJECT_ID('dbo.sp_NhaXuatBan_Update', 'P') IS NOT NULL DROP PROC dbo.sp_NhaXuatBan_Update;
GO
CREATE PROC dbo.sp_NhaXuatBan_Update (@MaNXB CHAR(5), @TenNXB NVARCHAR(100), @DiaChi NVARCHAR(200), @DienThoai VARCHAR(15)) AS
BEGIN
    UPDATE NHAXUATBAN SET TENNXB = @TenNXB, DIACHI = @DiaChi, SDT = @DienThoai WHERE MANXB = @MaNXB;
END;
GO
IF OBJECT_ID('dbo.sp_NhaXuatBan_Delete', 'P') IS NOT NULL DROP PROC dbo.sp_NhaXuatBan_Delete;
GO
CREATE PROC dbo.sp_NhaXuatBan_Delete (@MaNXB CHAR(5)) AS
BEGIN
    DELETE FROM NHAXUATBAN WHERE MANXB = @MaNXB; -- Bị chặn bởi Foreign Key nếu có sách
END;
GO

-- KHO (Warehouse) ------------------------------------------
IF OBJECT_ID('dbo.sp_Kho_SelectAll', 'P') IS NOT NULL DROP PROC dbo.sp_Kho_SelectAll;
GO
CREATE PROC dbo.sp_Kho_SelectAll AS
BEGIN
    SELECT MAKHO, TENKHO, VITRI, SUCCHUA FROM KHO ORDER BY MAKHO;
END;
GO
IF OBJECT_ID('dbo.sp_Kho_Insert', 'P') IS NOT NULL DROP PROC dbo.sp_Kho_Insert;
GO
CREATE PROC dbo.sp_Kho_Insert (@MaKho CHAR(5), @TenKho NVARCHAR(100), @ViTri NVARCHAR(100), @SucChua INT) AS
BEGIN
    IF EXISTS (SELECT 1 FROM KHO WHERE MAKHO = @MaKho) BEGIN RAISERROR(N'Mã Kho đã tồn tại.', 16, 1); RETURN; END
    INSERT INTO KHO(MAKHO, TENKHO, VITRI, SUCCHUA) VALUES (@MaKho, @TenKho, @ViTri, @SucChua);
END;
GO
IF OBJECT_ID('dbo.sp_Kho_Update', 'P') IS NOT NULL DROP PROC dbo.sp_Kho_Update;
GO
CREATE PROC dbo.sp_Kho_Update (@MaKho CHAR(5), @TenKho NVARCHAR(100), @ViTri NVARCHAR(100), @SucChua INT) AS
BEGIN
    UPDATE KHO SET TENKHO = @TenKho, VITRI = @ViTri, SUCCHUA = @SucChua WHERE MAKHO = @MaKho;
END;
GO
IF OBJECT_ID('dbo.sp_Kho_Delete', 'P') IS NOT NULL DROP PROC dbo.sp_Kho_Delete;
GO
CREATE PROC dbo.sp_Kho_Delete (@MaKho CHAR(5)) AS
BEGIN
    DELETE FROM KHO WHERE MAKHO = @MaKho; -- Bị chặn bởi Foreign Key nếu có sách
END;
GO

-- PHIEUPHAT (Penalty Slip) ----------------------------------
IF OBJECT_ID('dbo.sp_PhieuPhat_SelectAll', 'P') IS NOT NULL DROP PROC dbo.sp_PhieuPhat_SelectAll;
GO
CREATE PROC dbo.sp_PhieuPhat_SelectAll AS
BEGIN
    SELECT PP.MAPP, PP.MAPT, PT.MAPM, PT.NGAYTRA, PP.LYDO, PP.TIENPHAT
    FROM PHIEUPHAT PP JOIN PHIEUTRA PT ON PP.MAPT = PT.MAPT
    ORDER BY PP.MAPP DESC;
END;
GO
IF OBJECT_ID('dbo.sp_PhieuPhat_Delete', 'P') IS NOT NULL DROP PROC dbo.sp_PhieuPhat_Delete;
GO
CREATE PROC dbo.sp_PhieuPhat_Delete (@MaPP CHAR(5)) AS
BEGIN
    DELETE FROM PHIEUPHAT WHERE MAPP = @MaPP;
END;
GO

-- LỊCH SỬ HÓA ĐƠN (History/View) ------------------
IF OBJECT_ID('dbo.sp_HoaDon_SelectAll', 'P') IS NOT NULL DROP PROC dbo.sp_HoaDon_SelectAll;
GO
CREATE PROC dbo.sp_HoaDon_SelectAll AS
BEGIN
    SELECT HD.MAHD, HD.NGAYLAP, HD.TONGTIEN, DG.HOTEN AS TenDocGia, NV.HOTEN AS TenNhanVien
    FROM HOADON HD
    JOIN DOCGIA DG ON HD.MADG = DG.MADG
    JOIN NHANVIEN NV ON HD.MANV = NV.MANV
    ORDER BY HD.NGAYLAP DESC;
END;
GO

-- *******************************************************************
-- HỆ THỐNG & BÁO CÁO (GIỮ NGUYÊN)
-- *******************************************************************

-- ĐĂNG NHẬP
IF OBJECT_ID('sp_NhanVien_Login', 'P') IS NOT NULL DROP PROC sp_NhanVien_Login;
GO
CREATE PROC sp_NhanVien_Login (@TaiKhoan NVARCHAR(50), @MatKhau NVARCHAR(50)) AS
BEGIN
    SET NOCOUNT ON;
    -- 1. Đăng nhập của Nhân viên (Role: NHANVIEN)
    SELECT TOP 1 MANV, HOTEN, TAIKHOAN, N'NHANVIEN' AS [Role] 
    FROM NHANVIEN
    WHERE TAIKHOAN = @TaiKhoan AND MATKHAU = @MatKhau
    UNION ALL
    -- 2. Đăng nhập Admin (Role: ADMIN)
    SELECT TOP 1 NULL AS MANV, HoTen, TaiKhoan, N'ADMIN' AS [Role]
    FROM TAIKHOAN
    WHERE TaiKhoan = @TaiKhoan AND MatKhau = @MatKhau;
END;
GO

-- TẠO TÀI KHOẢN NHÂN VIÊN
IF OBJECT_ID('sp_NhanVien_Create', 'P') IS NOT NULL DROP PROC sp_NhanVien_Create;
GO
CREATE PROC sp_NhanVien_Create (@MaNV CHAR(5), @TaiKhoan NVARCHAR(50), @MatKhau NVARCHAR(50)) AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM NHANVIEN WHERE MANV = @MaNV) RAISERROR(N'Mã nhân viên không tồn tại', 16, 1);
    IF EXISTS (SELECT 1 FROM NHANVIEN WHERE TAIKHOAN = @TaiKhoan) RAISERROR(N'Tài khoản đã tồn tại', 16, 1);
    UPDATE NHANVIEN SET TAIKHOAN = @TaiKhoan, MATKHAU = @MatKhau WHERE MANV = @MaNV;
END;
GO

-- ĐỔI MẬT KHẨU
IF OBJECT_ID('sp_NhanVien_ChangePassword', 'P') IS NOT NULL DROP PROC sp_NhanVien_ChangePassword;
GO
CREATE PROC sp_NhanVien_ChangePassword (@TaiKhoan NVARCHAR(50), @MatKhauCu NVARCHAR(50), @MatKhauMoi NVARCHAR(50)) AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM NHANVIEN WHERE TAIKHOAN = @TaiKhoan AND MATKHAU = @MatKhauCu) RAISERROR(N'Sai tài khoản hoặc mật khẩu cũ', 16, 1);
    UPDATE NHANVIEN SET MATKHAU = @MatKhauMoi WHERE TAIKHOAN = @TaiKhoan;
END;
GO

-- BÁO CÁO DOANH THU THEO THÁNG
IF OBJECT_ID('dbo.sp_BaoCao_DoanhThuTheoThang', 'P') IS NOT NULL DROP PROC dbo.sp_BaoCao_DoanhThuTheoThang;
GO
CREATE PROC dbo.sp_BaoCao_DoanhThuTheoThang 
AS
BEGIN
    SELECT MONTH(NGAYLAP) AS Thang, YEAR(NGAYLAP) AS Nam, SUM(TONGTIEN) AS TongDoanhThu
    FROM HOADON
    GROUP BY YEAR(NGAYLAP), MONTH(NGAYLAP)
    ORDER BY Nam, Thang;
END;
GO

-- BÁO CÁO SỐ LƯỢT MƯỢN SÁCH THEO THÁNG
IF OBJECT_ID('dbo.sp_BaoCao_LuotMuonTheoThang', 'P') IS NOT NULL DROP PROC dbo.sp_BaoCao_LuotMuonTheoThang;
GO
CREATE PROC dbo.sp_BaoCao_LuotMuonTheoThang AS
BEGIN
    SELECT MONTH(NGAYMUON) AS Thang, YEAR(NGAYMUON) AS Nam, COUNT(MAPM) AS SoLuotMuon
    FROM PHIEUMUON
    GROUP BY YEAR(NGAYMUON), MONTH(NGAYMUON)
    ORDER BY Nam, Thang;
END;
GO

-- THÊM PHẢN HỒI HỖ TRỢ
IF OBJECT_ID('sp_ThemPhanHoi', 'P') IS NOT NULL DROP PROC sp_ThemPhanHoi;
GO
CREATE PROCEDURE sp_ThemPhanHoi (@HoTen NVARCHAR(100), @Email VARCHAR(100), @NoiDung NVARCHAR(MAX)) AS
BEGIN
    INSERT INTO PHANHOI_HOTRO (HOTEN, EMAIL, NOIDUNG) VALUES (@HoTen, @Email, @NoiDung);
END;
GO

------------------------------------------------------------
-- PHẦN 9: THIẾT LẬP BẢO MẬT & PHÂN QUYỀN
------------------------------------------------------------
USE master;
GO

-- Tạo Login
IF NOT EXISTS (SELECT name FROM sys.server_principals WHERE name = 'NVQuanLy') CREATE LOGIN NVQuanLy WITH PASSWORD = '123456';
IF NOT EXISTS (SELECT name FROM sys.server_principals WHERE name = 'NVBanHang') CREATE LOGIN NVBanHang WITH PASSWORD = '123456';
IF NOT EXISTS (SELECT name FROM sys.server_principals WHERE name = 'KhachXem') CREATE LOGIN KhachXem WITH PASSWORD = '123456';
GO

USE QL_THUVIEN;
GO
-- Tạo User
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'NVQuanLyUser') CREATE USER NVQuanLyUser FOR LOGIN NVQuanLy;
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'NVBanHangUser') CREATE USER NVBanHangUser FOR LOGIN NVBanHang;
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'KhachXemUser') CREATE USER KhachXemUser FOR LOGIN KhachXem;
GO

-- Tạo Role
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'role_QuanLy') CREATE ROLE role_QuanLy;
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'role_BanHang') CREATE ROLE role_BanHang;
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'role_KhachXem') CREATE ROLE role_KhachXem;
GO

-- CẤP QUYỀN CHO role_QuanLy (CRUD, Mượn Trả, Báo cáo)
GRANT SELECT, INSERT, UPDATE, DELETE ON DOCGIA TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON SACH TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON THELOAI TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON TACGIA TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON NHAXUATBAN TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON KHO TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON NHANVIEN TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON PHIEUMUON TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON CHITIET_PHIEUMUON TO role_QuanLy; -- QUAN TRỌNG
GRANT SELECT, INSERT, UPDATE, DELETE ON PHIEUTRA TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON PHIEUPHAT TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON HOADON TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON CHITIET_HOADON TO role_QuanLy;
GRANT SELECT ON TAIKHOAN TO role_QuanLy;

-- CẤP QUYỀN EXECUTE CHO role_QuanLy
GRANT EXECUTE ON sp_NhanVien_ChangePassword TO role_QuanLy;
GRANT EXECUTE ON sp_NhanVien_Create TO role_QuanLy; 
GRANT EXECUTE ON sp_NhanVien_TimKiem TO role_QuanLy;

GRANT EXECUTE ON sp_DocGia_SelectAll TO role_QuanLy;
GRANT EXECUTE ON sp_DocGia_Insert TO role_QuanLy;
GRANT EXECUTE ON sp_DocGia_Update TO role_QuanLy;
GRANT EXECUTE ON sp_DocGia_Delete TO role_QuanLy;

GRANT EXECUTE ON sp_Sach_SelectAll TO role_QuanLy;
GRANT EXECUTE ON sp_Sach_Insert TO role_QuanLy;
GRANT EXECUTE ON sp_Sach_Update TO role_QuanLy;
GRANT EXECUTE ON sp_Sach_Delete TO role_QuanLy;
GRANT EXECUTE ON sp_Sach_TimKiem TO role_QuanLy;

GRANT EXECUTE ON sp_MuonSach TO role_QuanLy;
GRANT EXECUTE ON sp_TraSach TO role_QuanLy;
GRANT EXECUTE ON sp_HoanTacTraSach TO role_QuanLy;
GRANT EXECUTE ON sp_ChiTietPhieuMuon_SelectByMaPM TO role_QuanLy; -- QUAN TRỌNG
GRANT EXECUTE ON sp_PhieuPhat_SelectAll TO role_QuanLy;
GRANT EXECUTE ON sp_PhieuPhat_Delete TO role_QuanLy;

GRANT EXECUTE ON sp_BaoCao_DoanhThuTheoThang TO role_QuanLy;
GRANT EXECUTE ON sp_BaoCao_LuotMuonTheoThang TO role_QuanLy;
GRANT EXECUTE ON sp_ThemPhanHoi TO role_QuanLy;

GRANT EXECUTE ON sp_TheLoai_SelectAll TO role_QuanLy;
GRANT EXECUTE ON sp_TheLoai_Insert TO role_QuanLy;
GRANT EXECUTE ON sp_TheLoai_Update TO role_QuanLy;
GRANT EXECUTE ON sp_TheLoai_Delete TO role_QuanLy;
GRANT EXECUTE ON sp_TacGia_SelectAll TO role_QuanLy;
GRANT EXECUTE ON sp_TacGia_Insert TO role_QuanLy;
GRANT EXECUTE ON sp_TacGia_Update TO role_QuanLy;
GRANT EXECUTE ON sp_TacGia_Delete TO role_QuanLy;
GRANT EXECUTE ON sp_NhaXuatBan_SelectAll TO role_QuanLy;
GRANT EXECUTE ON sp_NhaXuatBan_Insert TO role_QuanLy;
GRANT EXECUTE ON sp_NhaXuatBan_Update TO role_QuanLy;
GRANT EXECUTE ON sp_NhaXuatBan_Delete TO role_QuanLy;
GRANT EXECUTE ON sp_Kho_SelectAll TO role_QuanLy;
GRANT EXECUTE ON sp_Kho_Insert TO role_QuanLy;
GRANT EXECUTE ON sp_Kho_Update TO role_QuanLy;
GRANT EXECUTE ON sp_Kho_Delete TO role_QuanLy;

-- CẤP QUYỀN CHO role_BanHang (Chỉ mua bán sách)
GRANT SELECT ON SACH TO role_BanHang;
GRANT SELECT ON DOCGIA TO role_BanHang;
GRANT SELECT ON NHANVIEN TO role_BanHang;
GRANT SELECT, INSERT ON HOADON TO role_BanHang;
GRANT SELECT, INSERT ON CHITIET_HOADON TO role_BanHang;


-- CẤP QUYỀN CHO role_KhachXem (Chỉ xem danh mục sách)
GRANT SELECT ON SACH TO role_KhachXem;

-- Gán User vào Role
EXEC sp_addrolemember 'role_QuanLy', 'NVQuanLyUser';
EXEC sp_addrolemember 'role_BanHang', 'NVBanHangUser';
EXEC sp_addrolemember 'role_KhachXem', 'KhachXemUser';
GO

------------------------------------------------------------
-- PHẦN 10: THIẾT LẬP JOB BACKUP DỮ LIỆU
------------------------------------------------------------
USE msdb;
GO

-- Xóa Job cũ nếu có
IF EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'Backup_QLTHUVIEN')
    EXEC sp_delete_job @job_name = N'Backup_QLTHUVIEN', @delete_unused_schedule=1;
GO

-- Tạo Job mới
EXEC sp_add_job @job_name = N'Backup_QLTHUVIEN';

-- Bước Backup (LƯU Ý: Thay thế 'D:\Backup\QL_THUVIEN.bak' bằng đường dẫn thư mục thực tế của bạn)
EXEC sp_add_jobstep
    @job_name = N'Backup_QLTHUVIEN',
    @step_name = N'Full backup QLTHUVIEN',
    @subsystem = N'TSQL',
    @command = N' 
 BACKUP DATABASE QL_THUVIEN TO DISK = N''D:\Backup\QL_THUVIEN.bak'' WITH INIT; ',
    @database_name = N'master';

-- Tạo Schedule chạy hàng ngày vào 23:00 (11 PM)
EXEC sp_add_schedule
    @schedule_name = N'Backup_QLTHUVIEN_Daily',
    @freq_type = 4, -- daily
    @freq_interval = 1,
    @active_start_time = 230000; -- 23:00:00

EXEC sp_attach_schedule @job_name = N'Backup_QLTHUVIEN', @schedule_name = N'Backup_QLTHUVIEN_Daily';
EXEC sp_add_jobserver @job_name = N'Backup_QLTHUVIEN';
GO

------------------------------------------------------------
-- QUY TRÌNH KHÔI PHỤC DỮ LIỆU (RESTORE) TỪ FILE BACKUP
------------------------------------------------------------
/*
USE [master];
GO

-- Bước 1: Ngắt kết nối các user
ALTER DATABASE [QL_THUVIEN]
SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

-- Bước 2: Thực hiện Restore (Thay N'D:\Backup\QL_THUVIEN.bak' bằng đường dẫn thực tế)
RESTORE DATABASE [QL_THUVIEN]
FROM DISK = N'D:\Backup\QL_THUVIEN.bak' -- Đường dẫn file backup
WITH
FILE = 1,
NOUNLOAD,
REPLACE,
STATS = 5;

GO

-- Bước 3: Mở lại kết nối cho nhiều người dùng
ALTER DATABASE [QL_THUVIEN]
SET MULTI_USER;
GO
*/

PRINT N'------ HOÀN TẤT CÀI ĐẶT CƠ SỞ DỮ LIỆU QL_THUVIEN VỚI CHỨC NĂNG MƯỢN NHIỀU SÁCH ------';