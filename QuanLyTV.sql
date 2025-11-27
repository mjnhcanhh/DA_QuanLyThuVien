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

-- 6. BANG DOCGIA
CREATE TABLE DOCGIA (
    MADG CHAR(5) PRIMARY KEY,
    HOTEN NVARCHAR(100),
    NGAYSINH DATE,
    PHAI NVARCHAR(5),
    DIACHI NVARCHAR(200),
    SDT VARCHAR(15),
    EMAIL VARCHAR(100),
    NGAYDANGKY DATE DEFAULT GETDATE() -- Thêm cột này vì phần Kha có dùng
);

-- 7. BANG NHANVIEN
CREATE TABLE NHANVIEN (
    MANV CHAR(5) PRIMARY KEY,
    HOTEN NVARCHAR(100),
    PHAI NVARCHAR(5),
    CHUCVU NVARCHAR(50),
    NGAYVAOLAM DATE,
    LUONG FLOAT
    -- Cột TAIKHOAN và MATKHAU sẽ được thêm ở phần ALTER bên dưới theo kịch bản gốc
);

-- 8. BANG PHIEUMUON
CREATE TABLE PHIEUMUON (
    MAPM CHAR(5) PRIMARY KEY,
    MADG CHAR(5),
    MANV CHAR(5),
    MASACH CHAR(5),
    NGAYMUON DATE,
    HANTRA DATE
);

-- 9. BANG PHIEUTRA
CREATE TABLE PHIEUTRA (
    MAPT CHAR(5) PRIMARY KEY,
    MAPM CHAR(5),
    NGAYTRA DATE,
    TINHTRANG NVARCHAR(100)
);

-- 10. BANG PHIEUPHAT
CREATE TABLE PHIEUPHAT (
    MAPP CHAR(5) PRIMARY KEY,
    MAPT CHAR(5),
    LYDO NVARCHAR(255),
    TIENPHAT FLOAT
);

-- 11. BẢNG HOADON
CREATE TABLE HOADON (
    MAHD CHAR(5) PRIMARY KEY,
    NGAYLAP DATE,
    MADG CHAR(5),       
    MANV CHAR(5),       
    TONGTIEN MONEY
);

-- 12. BẢNG CHITIET_HOADON
CREATE TABLE CHITIET_HOADON (
    MAHD CHAR(5),
    MASACH CHAR(5),
    SOLUONG INT,
    DONGIA MONEY,
    THANHTIEN AS (SOLUONG * DONGIA) PERSISTED, 
    CONSTRAINT PK_CTHD PRIMARY KEY (MAHD, MASACH)
);
GO

-- TẠO KHÓA NGOẠI
ALTER TABLE SACH ADD FOREIGN KEY (MATL) REFERENCES THELOAI(MATL);
ALTER TABLE SACH ADD FOREIGN KEY (MATG) REFERENCES TACGIA(MATG);
ALTER TABLE SACH ADD FOREIGN KEY (MANXB) REFERENCES NHAXUATBAN(MANXB);
ALTER TABLE SACH ADD FOREIGN KEY (MAKHO) REFERENCES KHO(MAKHO);

ALTER TABLE PHIEUMUON ADD FOREIGN KEY (MADG) REFERENCES DOCGIA(MADG);
ALTER TABLE PHIEUMUON ADD FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV);
ALTER TABLE PHIEUMUON ADD FOREIGN KEY (MASACH) REFERENCES SACH(MASACH);

ALTER TABLE PHIEUTRA ADD FOREIGN KEY (MAPM) REFERENCES PHIEUMUON(MAPM);
ALTER TABLE PHIEUPHAT ADD FOREIGN KEY (MAPT) REFERENCES PHIEUTRA(MAPT);

ALTER TABLE HOADON 
ADD FOREIGN KEY (MADG) REFERENCES DOCGIA(MADG),
    FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV);

ALTER TABLE CHITIET_HOADON 
ADD FOREIGN KEY (MAHD) REFERENCES HOADON(MAHD),
    FOREIGN KEY (MASACH) REFERENCES SACH(MASACH);
GO

------------------------------------------------------------
-- PHẦN 3: NHẬP DỮ LIỆU MẪU (INSERT DATA)
------------------------------------------------------------
--1. THELOAI
INSERT INTO THELOAI VALUES
('TL001', N'Tiểu thuyết', N'Tác phẩm văn học hư cấu, có cốt truyện'),
('TL002', N'Khoa học', N'Sách nghiên cứu, khám phá khoa học'),
('TL003', N'Thiếu nhi', N'Dành cho trẻ em'),
('TL004', N'Lịch sử', N'Tư liệu và sự kiện lịch sử Việt Nam, thế giới'),
('TL005', N'Giáo trình', N'Sách phục vụ giảng dạy và học tập');

--2. TACGIA
INSERT INTO TACGIA VALUES
('TG001', N'Nguyễn Nhật Ánh', 1955, N'Việt Nam'),
('TG002', N'Stephen Hawking', 1942, N'Anh'),
('TG003', N'J.K. Rowling', 1965, N'Anh'),
('TG004', N'Harper Lee', 1926, N'Mỹ'),
('TG005', N'Trần Văn Nam', 1980, N'Việt Nam');

--3. NHAXUATBAN
INSERT INTO NHAXUATBAN VALUES
('NXB01', N'NXB Trẻ', N'161B Lý Chính Thắng, Q.3, TP.HCM', '02839316289'),
('NXB02', N'NXB Giáo Dục', N'81 Trần Hưng Đạo, Hà Nội', '02439438978'),
('NXB03', N'NXB Kim Đồng', N'55 Quang Trung, Hà Nội', '02438225566'),
('NXB04', N'NXB Khoa Học', N'24 Nguyễn Du, Hà Nội', '02438252288'),
('NXB05', N'NXB Văn Học', N'65 Nguyễn Du, Hà Nội', '02439432311');

--4. KHO
INSERT INTO KHO VALUES
('K001', N'Kho Chính', N'Tầng trệt - Thư viện trung tâm', 5000),
('K002', N'Kho Phụ 1', N'Tầng 2 - Khu A', 2000),
('K003', N'Kho Sách Thiếu nhi', N'Tầng 1 - Khu B', 1500);

--5. SACH
INSERT INTO SACH VALUES
('S001', N'Mắt Biếc', 1990, 85000, 30, 'TL001', 'TG001', 'NXB01', 'K001'),
('S002', N'Lược sử thời gian', 1988, 120000, 20, 'TL002', 'TG002', 'NXB04', 'K002'),
('S003', N'Harry Potter và Hòn đá Phù thủy', 1997, 95000, 25, 'TL003', 'TG003', 'NXB03', 'K003'),
('S004', N'Giết con chim nhại', 1960, 70000, 15, 'TL001', 'TG004', 'NXB05', 'K001'),
('S005', N'Cấu trúc dữ liệu và giải thuật', 2018, 110000, 10, 'TL005', 'TG005', 'NXB02', 'K002');

--6. DOCGIA
INSERT INTO DOCGIA(MADG, HOTEN, NGAYSINH, PHAI, DIACHI, SDT, EMAIL) VALUES
('DG001', N'Phan Mạnh Quỳnh', '2003-09-12', N'Nam', N'12 Trần Hưng Đạo, Q.1, TP.HCM', '0988777666', 'quynhphan@gmail.com'),
('DG002', N'Lê Thị Lan', '2001-03-22', N'Nữ', N'45 Nguyễn Thị Minh Khai, Q.3, TP.HCM', '0905123456', 'lanle@gmail.com'),
('DG003', N'Nguyễn Văn Hùng', '1999-05-10', N'Nam', N'25 Lê Lợi, TP.HCM', '0912456789', 'hungnguyen@gmail.com'),
('DG004', N'Trần Mai Anh', '2002-07-15', N'Nữ', N'78 Hai Bà Trưng, Q.1, TP.HCM', '0909988776', 'maianh@gmail.com'),
('DG005', N'Đỗ Quốc Tuấn', '2000-12-01', N'Nam', N'92 Lý Tự Trọng, Q.1, TP.HCM', '0977333444', 'tuando@gmail.com');

--7. NHANVIEN
INSERT INTO NHANVIEN VALUES
('NV001', N'Nguyễn Thị Hạnh', N'Nữ', N'Thủ thư', '2020-01-15', 9000000),
('NV002', N'Trần Văn Bình', N'Nam', N'Quản lý kho', '2019-06-10', 12000000),
('NV003', N'Lê Hoàng Nam', N'Nam', N'Nhân viên mượn trả', '2021-03-05', 8500000),
('NV004', N'Phạm Ngọc Anh', N'Nữ', N'Trợ lý thủ thư', '2022-09-20', 8000000),
('NV005', N'Nguyễn Văn Lợi', N'Nam', N'Kế toán', '2018-07-01', 10000000);

--8. PHIEUMUON
INSERT INTO PHIEUMUON VALUES
('PM001', 'DG001', 'NV003', 'S001', '2024-03-01', '2024-03-15'),
('PM002', 'DG002', 'NV001', 'S003', '2024-03-05', '2024-03-20'),
('PM003', 'DG003', 'NV004', 'S002', '2024-03-10', '2024-03-25'),
('PM004', 'DG004', 'NV002', 'S005', '2024-04-01', '2024-04-15'),
('PM005', 'DG005', 'NV005', 'S004', '2024-04-05', '2024-04-20'),
('PM006', 'DG001', 'NV003', 'S002', '2024-04-10', '2024-04-25'),
('PM007', 'DG002', 'NV001', 'S001', '2024-04-15', '2024-04-30'),
('PM008', 'DG003', 'NV002', 'S003', '2024-05-01', '2024-05-16'),
('PM009', 'DG004', 'NV004', 'S005', '2024-05-05', '2024-05-20'),
('PM010', 'DG005', 'NV005', 'S004', '2024-05-10', '2024-05-25');

--9. PHIEUTRA 
INSERT INTO PHIEUTRA VALUES
('PT001', 'PM001', '2024-03-14', N'Bình thường'),
('PT002', 'PM002', '2024-03-19', N'Rách nhẹ bìa'),
('PT003', 'PM003', '2024-03-24', N'Bình thường'),
('PT004', 'PM004', '2024-04-14', N'Bị ướt nhẹ'),
('PT005', 'PM005', '2024-04-19', N'Bình thường'),
('PT006', 'PM006', '2024-04-25', N'Trá trễ 1 ngày'),
('PT007', 'PM007', '2024-04-29', N'Bình thường'),
('PT008', 'PM008', '2024-05-15', N'Mất trang'),
('PT009', 'PM009', '2024-05-19', N'Bình thường'),
('PT010', 'PM010', '2024-05-24', N'Bình thường');

--10. PHIEUPHAT
INSERT INTO PHIEUPHAT VALUES
('PP001', 'PT002', N'Sách bị rách nhẹ bìa', 20000),
('PP002', 'PT004', N'Sách bị ướt nhẹ', 30000),
('PP003', 'PT006', N'Trả sách trễ hạn', 15000),
('PP004', 'PT008', N'Sách mất trang', 50000);

--11. HOADON 
INSERT INTO HOADON VALUES
('HD001', '2024-03-01', 'DG001', 'NV003', 255000),
('HD002', '2024-04-15', 'DG002', 'NV001', 190000),
('HD003', '2024-05-20', 'DG004', 'NV005', 85000),
('HD004', '2024-06-02', 'DG003', 'NV002', 240000),
('HD005', '2024-06-25', 'DG005', 'NV004', 95000),
('HD006', '2024-07-10', 'DG001', 'NV003', 330000),
('HD007', '2024-08-01', 'DG002', 'NV005', 180000),
('HD008', '2024-09-14', 'DG004', 'NV001', 275000),
('HD009', '2024-10-05', 'DG005', 'NV002', 220000),
('HD010', '2024-11-11', 'DG003', 'NV004', 410000);

--12. CHITIET_HOADON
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
('HD010', 'S004', 1, 70000);
GO

------------------------------------------------------------
-- PHẦN 4: THIẾT LẬP RÀNG BUỘC (CONSTRAINTS)
------------------------------------------------------------
-- (Giữ nguyên như cũ)
ALTER TABLE THELOAI ADD CONSTRAINT UQ_THELOAI_TENTL UNIQUE (TENTL), CONSTRAINT CK_THELOAI_MOTA CHECK (LEN(MOTA) > 0);
ALTER TABLE TACGIA ADD CONSTRAINT UQ_TACGIA_TENTG UNIQUE (TENTG), CONSTRAINT CK_TACGIA_NAMSINH CHECK (NAMSINH BETWEEN 1800 AND YEAR(GETDATE())), CONSTRAINT DF_TACGIA_QUOCTICH DEFAULT N'Việt Nam' FOR QUOCTICH;
ALTER TABLE NHAXUATBAN ADD CONSTRAINT UQ_NHAXUATBAN_TEN UNIQUE (TENNXB), CONSTRAINT UQ_NHAXUATBAN_SDT UNIQUE (SDT), CONSTRAINT CK_NHAXUATBAN_SDT CHECK (LEN(SDT) >= 8), CONSTRAINT DF_NHAXUATBAN_DIACHI DEFAULT N'Chưa cập nhật' FOR DIACHI;
ALTER TABLE KHO ADD CONSTRAINT UQ_KHO_TEN UNIQUE (TENKHO), CONSTRAINT CK_KHO_SUCCHUA CHECK (SUCCHUA > 0), CONSTRAINT DF_KHO_VITRI DEFAULT N'Chưa xác định' FOR VITRI;
ALTER TABLE SACH ADD CONSTRAINT CK_SACH_GIA CHECK (GIA >= 0), CONSTRAINT CK_SACH_SOLUONG CHECK (SOLUONG >= 0), CONSTRAINT CK_SACH_NAMXB CHECK (NAMXB BETWEEN 1800 AND YEAR(GETDATE())), CONSTRAINT UQ_SACH_TENNXB UNIQUE (TENSACH, MANXB), CONSTRAINT DF_SACH_SOLUONG DEFAULT 0 FOR SOLUONG;
ALTER TABLE DOCGIA ADD CONSTRAINT CK_DOCGIA_PHAI CHECK (PHAI IN (N'Nam', N'Nữ')), CONSTRAINT CK_DOCGIA_NGAYSINH CHECK (YEAR(NGAYSINH) <= YEAR(GETDATE()) - 10), CONSTRAINT UQ_DOCGIA_SDT UNIQUE (SDT), CONSTRAINT UQ_DOCGIA_EMAIL UNIQUE (EMAIL), CONSTRAINT DF_DOCGIA_PHAI DEFAULT N'Nam' FOR PHAI;
ALTER TABLE NHANVIEN ADD CONSTRAINT CK_NHANVIEN_PHAI CHECK (PHAI IN (N'Nam', N'Nữ')), CONSTRAINT CK_NHANVIEN_LUONG CHECK (LUONG > 0), CONSTRAINT UQ_NHANVIEN_HOTEN UNIQUE (HOTEN, NGAYVAOLAM), CONSTRAINT DF_NHANVIEN_CHUCVU DEFAULT N'Nhân viên' FOR CHUCVU;
ALTER TABLE PHIEUMUON ADD CONSTRAINT CK_PHIEUMUON_NGAY CHECK (NGAYMUON <= HANTRA), CONSTRAINT DF_PHIEUMUON_NGAYMUON DEFAULT GETDATE() FOR NGAYMUON;
ALTER TABLE PHIEUTRA ADD CONSTRAINT CK_PHIEUTRA_NGAY CHECK (NGAYTRA >= '2000-01-01'), CONSTRAINT DF_PHIEUTRA_TINHTRANG DEFAULT N'Bình thường' FOR TINHTRANG;
ALTER TABLE PHIEUPHAT ADD CONSTRAINT CK_PHIEUPHAT_TIEN CHECK (TIENPHAT >= 0), CONSTRAINT DF_PHIEUPHAT_TIEN DEFAULT 0 FOR TIENPHAT;
ALTER TABLE HOADON ADD CONSTRAINT CK_HOADON_TONGTIEN CHECK (TONGTIEN >= 0), CONSTRAINT DF_HOADON_NGAYLAP DEFAULT GETDATE() FOR NGAYLAP, CONSTRAINT UQ_HOADON UNIQUE (MADG, NGAYLAP);
ALTER TABLE CHITIET_HOADON ADD CONSTRAINT CK_CTHD_SOLUONG CHECK (SOLUONG > 0), CONSTRAINT CK_CTHD_DONGIA CHECK (DONGIA >= 0), CONSTRAINT DF_CTHD_SOLUONG DEFAULT 1 FOR SOLUONG;
GO


----------------------------------------------------------------------
-- PHẦN CỦA HOÀNG (CHƯƠNG 2)
----------------------------------------------------------------------

---- PROCEDURE: sp_ThemPhieuMuon (Hoàng) ----
IF OBJECT_ID('sp_ThemPhieuMuon_Hoang', 'P') IS NOT NULL DROP PROC sp_ThemPhieuMuon_Hoang;
GO
CREATE PROCEDURE sp_ThemPhieuMuon_Hoang
    @MAPM CHAR(5), @MADG CHAR(5), @MANV CHAR(5), @MASACH CHAR(5)
AS
BEGIN
    INSERT INTO PHIEUMUON VALUES (@MAPM, @MADG, @MANV, @MASACH, GETDATE(), DATEADD(DAY,7,GETDATE()));
    UPDATE SACH SET SOLUONG = SOLUONG - 1 WHERE MASACH = @MASACH;
END; 
GO

----- FUNCTION: fn_TongTienPhat -----
IF OBJECT_ID('fn_TongTienPhat', 'FN') IS NOT NULL DROP FUNCTION fn_TongTienPhat;
GO
CREATE FUNCTION fn_TongTienPhat(@MADG CHAR(5))
RETURNS FLOAT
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
-- Gọi hàm
SELECT dbo.fn_TongTienPhat('DG001');

----- TRIGGER: trg_TraSach -----
IF OBJECT_ID('trg_TraSach', 'TR') IS NOT NULL DROP TRIGGER trg_TraSach;
GO
CREATE TRIGGER trg_TraSach
ON PHIEUTRA
AFTER INSERT
AS
BEGIN
    UPDATE SACH
    SET SOLUONG = SOLUONG + 1
    WHERE MASACH IN (SELECT MASACH FROM PHIEUMUON WHERE MAPM IN (SELECT MAPM FROM INSERTED));
END;
GO

--- CURSOR: Thống kê độc giả trễ hạn ---
DECLARE cur_TreHan CURSOR FOR
SELECT MADG, HANTRA FROM PHIEUMUON WHERE HANTRA < GETDATE();

OPEN cur_TreHan;
DECLARE @MADG CHAR(5), @HANTRA DATE;

FETCH NEXT FROM cur_TreHan INTO @MADG, @HANTRA;
WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT N'Độc giả ' + @MADG + N' đã trễ hạn trả sách từ ' + CONVERT(VARCHAR, @HANTRA);
    FETCH NEXT FROM cur_TreHan INTO @MADG, @HANTRA;
END;
CLOSE cur_TreHan;
DEALLOCATE cur_TreHan;

---- TRANSACTION: Phiếu mượn PM011 (Hoàng) ----
BEGIN TRANSACTION
    BEGIN TRY
        -- 1. Thêm phiếu mượn mới (Sử dụng PM011)
        INSERT INTO PHIEUMUON (MAPM, MADG, MANV, MASACH, NGAYMUON, HANTRA)
        VALUES ('PM011', 'DG002', 'NV003', 'S003', GETDATE(), DATEADD(DAY, 7, GETDATE()));

        -- 2. Giảm số lượng
        UPDATE SACH SET SOLUONG = SOLUONG - 1 WHERE MASACH = 'S003';

        -- 3. Kiểm tra lỗi
        IF (SELECT SOLUONG FROM SACH WHERE MASACH = 'S003') < 0
        BEGIN
            RAISERROR (N'Số lượng sách không đủ để mượn!', 16, 1);
        END

        COMMIT TRANSACTION;
        PRINT N'Hoàng: Mượn sách PM011 thành công.';
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        PRINT N'Hoàng: Giao dịch thất bại: ' + ERROR_MESSAGE();
    END CATCH;
GO


----------------------------------------------------------------------
-- PHẦN CỦA THANH TRÚC (CHƯƠNG 2)
----------------------------------------------------------------------
-- ĐỔI TÊN ĐỂ TRÁNH TRÙNG VỚI HOÀNG VÀ KHA

-- 1. PROCEDURE: SP_ThemPhieuMuon_Truc
IF OBJECT_ID('SP_ThemPhieuMuon_Truc', 'P') IS NOT NULL DROP PROC SP_ThemPhieuMuon_Truc;
GO
CREATE PROCEDURE SP_ThemPhieuMuon_Truc
    @MAPM CHAR(5), @MADG CHAR(5), @MANV CHAR(5), @MASACH CHAR(5), @NGAYMUON DATE, @HANTRA DATE
AS
BEGIN
    IF NOT EXISTS (SELECT * FROM SACH WHERE MASACH = @MASACH)
    BEGIN
        PRINT N'Sách không tồn tại!';
        RETURN;
    END
    INSERT INTO PHIEUMUON (MAPM, MADG, MANV, MASACH, NGAYMUON, HANTRA)
    VALUES (@MAPM, @MADG, @MANV, @MASACH, @NGAYMUON, @HANTRA);
    PRINT N'Đã thêm phiếu mượn thành công!';
END;
GO
-- Gọi thử (Dùng PM012 để tránh trùng PM011 của Hoàng)
EXEC SP_ThemPhieuMuon_Truc 'PM012', 'DG001', 'NV003', 'S001', '2024-06-01', '2024-06-15';

-- 2. FUNCTION: FN_TongTienHoaDon_Truc
IF OBJECT_ID('FN_TongTienHoaDon_Truc', 'FN') IS NOT NULL DROP FUNCTION FN_TongTienHoaDon_Truc;
GO
CREATE FUNCTION FN_TongTienHoaDon_Truc (@MAHD CHAR(5))
RETURNS MONEY
AS
BEGIN
    DECLARE @Tong MONEY;
    SELECT @Tong = SUM(THANHTIEN) FROM CHITIET_HOADON WHERE MAHD = @MAHD;
    RETURN ISNULL(@Tong, 0);
END;
GO
SELECT dbo.FN_TongTienHoaDon_Truc('HD004') AS TongTien_Truc;

-- 3. TRIGGER: TRG_GiamSoLuongSach_Truc
IF OBJECT_ID('TRG_GiamSoLuongSach_Truc', 'TR') IS NOT NULL DROP TRIGGER TRG_GiamSoLuongSach_Truc;
GO
CREATE TRIGGER TRG_GiamSoLuongSach_Truc
ON CHITIET_HOADON
AFTER INSERT
AS
BEGIN
    UPDATE s SET s.SOLUONG = s.SOLUONG - i.SOLUONG
    FROM SACH AS s INNER JOIN inserted AS i ON s.MASACH = i.MASACH;
    PRINT N'Trúc: Đã cập nhật lại số lượng sách trong kho!';
END;
GO
-- Test insert (Trigger của Trúc sẽ chạy)
INSERT INTO CHITIET_HOADON (MAHD, MASACH, SOLUONG, DONGIA) VALUES ('HD010', 'S005', 1, 110000);

-- 4. CURSOR
DECLARE @MAHD_Truc CHAR(5), @TongTien_Truc MONEY;
DECLARE cur_HoaDon_Truc CURSOR FOR SELECT MAHD FROM HOADON;

OPEN cur_HoaDon_Truc;
FETCH NEXT FROM cur_HoaDon_Truc INTO @MAHD_Truc;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @TongTien_Truc = dbo.FN_TongTienHoaDon_Truc(@MAHD_Truc);
    PRINT N'Hóa đơn ' + @MAHD_Truc + N' có tổng tiền: ' + CAST(@TongTien_Truc AS NVARCHAR(20));
    FETCH NEXT FROM cur_HoaDon_Truc INTO @MAHD_Truc;
END
CLOSE cur_HoaDon_Truc;
DEALLOCATE cur_HoaDon_Truc;
GO

-- 5. TRANSACTION (Trúc)
BEGIN TRANSACTION;
    UPDATE SACH SET SOLUONG = SOLUONG - 1 WHERE MASACH = 'S001';
    IF @@ERROR <> 0
    BEGIN
        ROLLBACK TRANSACTION;
        PRINT N'Cập nhật thất bại!';
    END
    ELSE
    BEGIN
        COMMIT TRANSACTION;
        PRINT N'Trúc: Cập nhật S001 thành công!';
    END;
GO


----------------------------------------------------------------------
-- PHẦN CỦA KHA (CHƯƠNG 2)
----------------------------------------------------------------------

-- 1. PROCEDURE: sp_ThemDocGia
IF OBJECT_ID('sp_ThemDocGia', 'P') IS NOT NULL DROP PROC sp_ThemDocGia;
GO
CREATE PROCEDURE sp_ThemDocGia
    @MADG CHAR(5) = NULL,
    @HoTen NVARCHAR(100),
    @GioiTinh NVARCHAR(5),
    @NgaySinh DATE = NULL,
    @DiaChi NVARCHAR(200) = NULL,
    @SDT VARCHAR(15),
    @Email VARCHAR(100) = NULL
AS
BEGIN
    IF EXISTS (SELECT 1 FROM DOCGIA WHERE SDT = @SDT)
    BEGIN
        RAISERROR(N'Số điện thoại đã tồn tại', 16, 1);
        RETURN;
    END
    -- Logic sinh mã (demo)
    IF @MADG IS NULL SET @MADG = 'DG' + RIGHT('000' + CAST(FLOOR(RAND()*100) AS VARCHAR),3); 
    
    INSERT INTO DOCGIA(MADG, HOTEN, NGAYSINH, PHAI, DIACHI, SDT, EMAIL, NGAYDANGKY)
    VALUES (@MADG, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @SDT, @Email, GETDATE());
END;
GO

-- 2. FUNCTION: FN_TongTienHoaDon_Kha (Đổi tên vì trùng với Trúc)
IF OBJECT_ID('FN_TongTienHoaDon_Kha', 'FN') IS NOT NULL DROP FUNCTION FN_TongTienHoaDon_Kha;
GO
CREATE FUNCTION FN_TongTienHoaDon_Kha (@MAHD CHAR(5))
RETURNS MONEY
AS
BEGIN
    DECLARE @Tong MONEY;
    SELECT @Tong = SUM(THANHTIEN) FROM CHITIET_HOADON WHERE MAHD = @MAHD;
    RETURN ISNULL(@Tong, 0);
END;
GO

-- 3. TRIGGER: TRG_GiamSoLuongSach_Kha (Đổi tên vì trùng với Trúc)
-- LƯU Ý: Disable trigger của Trúc trước để không bị trừ tồn kho 2 lần
DISABLE TRIGGER TRG_GiamSoLuongSach_Truc ON CHITIET_HOADON;
GO

IF OBJECT_ID('TRG_GiamSoLuongSach_Kha', 'TR') IS NOT NULL DROP TRIGGER TRG_GiamSoLuongSach_Kha;
GO
CREATE TRIGGER TRG_GiamSoLuongSach_Kha
ON CHITIET_HOADON
AFTER INSERT
AS
BEGIN
    UPDATE s SET s.SOLUONG = s.SOLUONG - i.SOLUONG
    FROM SACH s JOIN INSERTED i ON s.MASACH = i.MASACH;
    PRINT N'Kha: Đã cập nhật tồn kho (Trigger của Kha)';
END;
GO

-- 4. CURSOR
DECLARE cur_TreHan_Kha CURSOR FOR
SELECT MADG, HANTRA FROM PHIEUMUON WHERE HANTRA < GETDATE();

OPEN cur_TreHan_Kha;
DECLARE @MADG_Kha CHAR(5), @HANTRA_Kha DATE;
FETCH NEXT FROM cur_TreHan_Kha INTO @MADG_Kha, @HANTRA_Kha;
WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT N'Kha: Độc giả ' + @MADG_Kha + N' trễ hạn ' + CONVERT(VARCHAR(10), @HANTRA_Kha, 120);
    FETCH NEXT FROM cur_TreHan_Kha INTO @MADG_Kha, @HANTRA_Kha;
END;
CLOSE cur_TreHan_Kha;
DEALLOCATE cur_TreHan_Kha;

-- 5. TRANSACTION (Kha) - Đổi thành PM013 để không trùng PM011, PM012
BEGIN TRANSACTION;
BEGIN TRY
    DECLARE @MAPM_Kha CHAR(5) = 'PM013'; 
    DECLARE @MADG_Kha_T CHAR(5) = 'DG002';
    DECLARE @MANV_Kha CHAR(5) = 'NV003';
    DECLARE @MASACH_Kha CHAR(5) = 'S003';

    IF NOT EXISTS (SELECT 1 FROM SACH WHERE MASACH = @MASACH_Kha)
        RAISERROR(N'Sách không tồn tại', 16, 1);

    IF (SELECT SOLUONG FROM SACH WHERE MASACH = @MASACH_Kha) < 1
        RAISERROR(N'Số lượng sách không đủ', 16, 1);

    INSERT INTO PHIEUMUON (MAPM, MADG, MANV, MASACH, NGAYMUON, HANTRA)
    VALUES (@MAPM_Kha, @MADG_Kha_T, @MANV_Kha, @MASACH_Kha, GETDATE(), DATEADD(DAY, 14, GETDATE()));

    UPDATE SACH SET SOLUONG = SOLUONG - 1 WHERE MASACH = @MASACH_Kha;

    COMMIT TRANSACTION;
    PRINT N'Kha: Mượn sách PM013 thành công.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT N'Kha: Giao dịch thất bại: ' + ERROR_MESSAGE();
END CATCH;
GO


----------------------------------------------------------------------
-- PHẦN CỦA MINH (CHƯƠNG 2 & 4)
----------------------------------------------------------------------
-- 1. PROCEDURE: sp_ThemSach
IF OBJECT_ID('sp_ThemSach', 'P') IS NOT NULL DROP PROC sp_ThemSach;
GO
CREATE PROCEDURE sp_ThemSach
    @MASACH CHAR(5), @TENSACH NVARCHAR(200), @NAMXB INT, @GIA MONEY,
    @SOLUONG INT, @MATL CHAR(5), @MATG CHAR(5), @MANXB CHAR(5), @MAKHO CHAR(5)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM SACH WHERE MASACH = @MASACH)
    BEGIN
        PRINT N'Mã sách đã tồn tại!';
        RETURN;
    END
    INSERT INTO SACH VALUES (@MASACH, @TENSACH, @NAMXB, @GIA, @SOLUONG, @MATL, @MATG, @MANXB, @MAKHO);
    PRINT N'Đã thêm sách mới thành công!';
END;
GO
-- Demo
EXEC sp_ThemSach 'S011', N'Sách luyện thi CNTT', 2024, 95000, 10, 'TL005', 'TG005', 'NXB02', 'K001';
EXEC sp_ThemSach 'S012', N'Màu của nước', 2021, 120000, 25, 'TL001', 'TG005', 'NXB02', 'K001';

-- 2. FUNCTION: fn_TongTienTheoDocGia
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

-- 3. TRIGGER: trg_KhongXoaSachDaBan
IF OBJECT_ID('trg_KhongXoaSachDaBan', 'TR') IS NOT NULL DROP TRIGGER trg_KhongXoaSachDaBan;
GO
CREATE TRIGGER trg_KhongXoaSachDaBan
ON SACH
INSTEAD OF DELETE
AS
BEGIN
    IF EXISTS (SELECT 1 FROM CHITIET_HOADON c JOIN DELETED d ON c.MASACH = d.MASACH)
    BEGIN
        PRINT N'Không thể xóa sách vì đã có trong hóa đơn bán!';
        RETURN;
    END
    DELETE FROM SACH WHERE MASACH IN (SELECT MASACH FROM DELETED);
    PRINT N'Đã xóa sách thành công!';
END;
GO

-- 4. CURSOR DOANH THU
DECLARE cur_DoanhThu CURSOR FOR
SELECT MONTH(NGAYLAP) AS Thang, SUM(TONGTIEN) AS TongTien
FROM HOADON GROUP BY MONTH(NGAYLAP) ORDER BY Thang;

OPEN cur_DoanhThu;
DECLARE @Thang INT, @TongTien MONEY;
FETCH NEXT FROM cur_DoanhThu INTO @Thang, @TongTien;
WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT N'Tháng ' + CAST(@Thang AS NVARCHAR(2)) + N': Doanh thu = ' + CAST(@TongTien AS NVARCHAR(20));
    FETCH NEXT FROM cur_DoanhThu INTO @Thang, @TongTien;
END;
CLOSE cur_DoanhThu;
DEALLOCATE cur_DoanhThu;
GO

-- 5. TRANSACTION MƯỢN SÁCH (MINH)
BEGIN TRANSACTION
    BEGIN TRY
        DECLARE @MASACH_Minh CHAR(5) = 'S002';
        UPDATE SACH SET SOLUONG = SOLUONG - 2 WHERE MASACH = @MASACH_Minh;
        IF (SELECT SOLUONG FROM SACH WHERE MASACH = @MASACH_Minh) < 0
            RAISERROR(N'Sách trong kho không đủ!', 16, 1);
        COMMIT TRANSACTION;
        PRINT N'Minh: Mượn sách thành công.';
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        PRINT N'Minh: Giao dịch bị hủy: ' + ERROR_MESSAGE();
    END CATCH;
GO


----------------------------------------------------------------------
-- PHẦN ĐĂNG NHẬP VÀ QUẢN LÝ (Chương 4 - Minh & Demo Nhân Viên)
----------------------------------------------------------------------
-- Cập nhật bảng NV
IF COL_LENGTH('NHANVIEN', 'TAIKHOAN') IS NULL ALTER TABLE NHANVIEN ADD TAIKHOAN NVARCHAR(50) NULL;
IF COL_LENGTH('NHANVIEN', 'MATKHAU') IS NULL ALTER TABLE NHANVIEN ADD MATKHAU NVARCHAR(50) NULL;
GO

-- Bảng TAIKHOAN Admin
IF OBJECT_ID('TAIKHOAN', 'U') IS NULL
BEGIN
    CREATE TABLE TAIKHOAN (
        ID INT IDENTITY PRIMARY KEY,
        TaiKhoan NVARCHAR(50) UNIQUE NOT NULL,
        MatKhau  NVARCHAR(50) NOT NULL,
        HoTen    NVARCHAR(100) NOT NULL
    );
    INSERT INTO TAIKHOAN(TaiKhoan, MatKhau, HoTen) VALUES ('admin', '123', N'Quản trị hệ thống');
END
GO

-- Proc Login
IF OBJECT_ID('sp_NhanVien_Login', 'P') IS NOT NULL DROP PROC sp_NhanVien_Login;
GO
CREATE PROC sp_NhanVien_Login
    @TaiKhoan NVARCHAR(50), @MatKhau  NVARCHAR(50)
AS
BEGIN
    SELECT MANV, HOTEN, TAIKHOAN FROM NHANVIEN WHERE TAIKHOAN = @TaiKhoan AND MATKHAU = @MatKhau;
END;
GO

-- Proc Create User
IF OBJECT_ID('sp_NhanVien_Create', 'P') IS NOT NULL DROP PROC sp_NhanVien_Create;
GO
CREATE PROC sp_NhanVien_Create
    @MaNV CHAR(5), @TaiKhoan NVARCHAR(50), @MatKhau NVARCHAR(50)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM NHANVIEN WHERE MANV = @MaNV)
        RAISERROR(N'Mã nhân viên không tồn tại', 16, 1);
    IF EXISTS (SELECT 1 FROM NHANVIEN WHERE TAIKHOAN = @TaiKhoan)
        RAISERROR(N'Tài khoản đã tồn tại', 16, 1);
    UPDATE NHANVIEN SET TAIKHOAN = @TaiKhoan, MATKHAU = @MatKhau WHERE MANV = @MaNV;
END;
GO

-- Proc Change Password
IF OBJECT_ID('sp_NhanVien_ChangePassword', 'P') IS NOT NULL DROP PROC sp_NhanVien_ChangePassword;
GO
CREATE PROC sp_NhanVien_ChangePassword
    @TaiKhoan NVARCHAR(50), @MatKhauCu NVARCHAR(50), @MatKhauMoi NVARCHAR(50)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM NHANVIEN WHERE TAIKHOAN = @TaiKhoan AND MATKHAU = @MatKhauCu)
        RAISERROR(N'Sai tài khoản hoặc mật khẩu cũ', 16, 1);
    UPDATE NHANVIEN SET MATKHAU = @MatKhauMoi WHERE TAIKHOAN = @TaiKhoan;
END;
GO

----------------------------------------------------------------------
-- PHẦN CỦA THANH TRÚC (CHƯƠNG 3) - SECURITY
----------------------------------------------------------------------
USE master;
GO
-- Tạo Login (Check if exists)
IF NOT EXISTS (SELECT name FROM sys.server_principals WHERE name = 'NVQuanLy')
    CREATE LOGIN NVQuanLy WITH PASSWORD = '123456';
IF NOT EXISTS (SELECT name FROM sys.server_principals WHERE name = 'NVBanHang')
    CREATE LOGIN NVBanHang WITH PASSWORD = '123456';
IF NOT EXISTS (SELECT name FROM sys.server_principals WHERE name = 'KhachXem')
    CREATE LOGIN KhachXem WITH PASSWORD = '123456';
GO

USE QL_THUVIEN;
GO
-- Tạo User
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'NVQuanLyUser')
    CREATE USER NVQuanLyUser FOR LOGIN NVQuanLy;
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'NVBanHangUser')
    CREATE USER NVBanHangUser FOR LOGIN NVBanHang;
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'KhachXemUser')
    CREATE USER KhachXemUser FOR LOGIN KhachXem;
GO

-- Tạo Role
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'role_QuanLy') CREATE ROLE role_QuanLy;
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'role_BanHang') CREATE ROLE role_BanHang;
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'role_KhachXem') CREATE ROLE role_KhachXem;
GO

-- Cấp quyền
GRANT SELECT, INSERT, UPDATE, DELETE ON SACH TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON HOADON TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON CHITIET_HOADON TO role_QuanLy;

GRANT SELECT, INSERT ON HOADON TO role_BanHang;
GRANT SELECT, INSERT ON CHITIET_HOADON TO role_BanHang;
GRANT SELECT ON SACH TO role_BanHang;

GRANT SELECT ON SACH TO role_KhachXem;

-- Add Member
EXEC sp_addrolemember 'role_QuanLy', 'NVQuanLyUser';
EXEC sp_addrolemember 'role_BanHang', 'NVBanHangUser';
EXEC sp_addrolemember 'role_KhachXem', 'KhachXemUser';
GO


----------------------------------------------------------------------
-- PHẦN CỦA KHA (CHƯƠNG 3) - BACKUP
----------------------------------------------------------------------
USE msdb;
GO

-- Job Backup: Xóa Job cũ nếu có để tạo mới
IF EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'Backup_QLTHUVIEN')
    EXEC sp_delete_job @job_name = N'Backup_QLTHUVIEN', @delete_unused_schedule=1;
GO

-- Tạo Job mới
EXEC sp_add_job @job_name = N'Backup_QLTHUVIEN';

-- Bước Backup (Chú ý: Đã comment dòng lệnh thực thi để tránh lỗi path D:\Backup trên máy khác)
EXEC sp_add_jobstep
    @job_name = N'Backup_QLTHUVIEN',
    @step_name = N'Full backup QLTHUVIEN',
    @subsystem = N'TSQL',
    @command = N'-- BACKUP DATABASE QL_THUVIEN TO DISK = N''C:\Backup_QLTHUVIEN.bak'' WITH INIT; -- Bỏ comment nếu muốn chạy thật',
    @database_name = N'master';

EXEC sp_add_schedule
    @schedule_name = N'Backup_QLTHUVIEN_Daily',
    @freq_type = 4, -- daily
    @freq_interval = 1,
    @active_start_time = 230000;

EXEC sp_attach_schedule @job_name = N'Backup_QLTHUVIEN', @schedule_name = N'Backup_QLTHUVIEN_Daily';
EXEC sp_add_jobserver @job_name = N'Backup_QLTHUVIEN';
GO

PRINT N'------ HOÀN TẤT CÀI ĐẶT CƠ SỞ DỮ LIỆU NHÓM 3 ------';