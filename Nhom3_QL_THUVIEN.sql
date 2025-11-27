--TẠO DATABSE--
CREATE DATABASE QL_THUVIEN 
GO 
------
USE QL_THUVIEN
-----
-- Tạo cơ sở dữ liệu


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
    EMAIL VARCHAR(100)
);

-- 7. BANG NHANVIEN
CREATE TABLE NHANVIEN (
    MANV CHAR(5) PRIMARY KEY,
    HOTEN NVARCHAR(100),
    PHAI NVARCHAR(5),
    CHUCVU NVARCHAR(50),
    NGAYVAOLAM DATE,
    LUONG FLOAT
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
    MADG CHAR(5),       -- Độc giả mua hoặc trả phí
    MANV CHAR(5),       -- Nhân viên lập hóa đơn
    TONGTIEN MONEY
);

-- 12. BẢNG CHITIET_HOADON
CREATE TABLE CHITIET_HOADON (
    MAHD CHAR(5),
    MASACH CHAR(5),
    SOLUONG INT,
    DONGIA MONEY,
    THANHTIEN AS (SOLUONG * DONGIA) PERSISTED, -- Cột tính tự động
    CONSTRAINT PK_CTHD PRIMARY KEY (MAHD, MASACH)
);
GO

-- 
ALTER TABLE SACH ADD FOREIGN KEY (MATL) REFERENCES THELOAI(MATL);
ALTER TABLE SACH ADD FOREIGN KEY (MATG) REFERENCES TACGIA(MATG);
ALTER TABLE SACH ADD FOREIGN KEY (MANXB) REFERENCES NHAXUATBAN(MANXB);
ALTER TABLE SACH ADD FOREIGN KEY (MAKHO) REFERENCES KHO(MAKHO);

-- 
ALTER TABLE PHIEUMUON ADD FOREIGN KEY (MADG) REFERENCES DOCGIA(MADG);
ALTER TABLE PHIEUMUON ADD FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV);
ALTER TABLE PHIEUMUON ADD FOREIGN KEY (MASACH) REFERENCES SACH(MASACH);

-- 
ALTER TABLE PHIEUTRA ADD FOREIGN KEY (MAPM) REFERENCES PHIEUMUON(MAPM);

-- 
ALTER TABLE PHIEUPHAT ADD FOREIGN KEY (MAPT) REFERENCES PHIEUTRA(MAPT);
GO
-- Khóa ngoại cho HOADON
ALTER TABLE HOADON 
ADD FOREIGN KEY (MADG) REFERENCES DOCGIA(MADG),
    FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV);

-- Khóa ngoại cho CHITIET_HOADON
ALTER TABLE CHITIET_HOADON 
ADD FOREIGN KEY (MAHD) REFERENCES HOADON(MAHD),
    FOREIGN KEY (MASACH) REFERENCES SACH(MASACH);
GO

DELETE FROM CHITIET_HOADON;
DELETE FROM HOADON;
DELETE FROM PHIEUPHAT;
DELETE FROM PHIEUTRA;
DELETE FROM PHIEUMUON;
DELETE FROM NHANVIEN;
DELETE FROM DOCGIA;
DELETE FROM SACH;
DELETE FROM KHO;
DELETE FROM NHAXUATBAN;
DELETE FROM TACGIA;
DELETE FROM THELOAI;


--1️. BẢNG THỂ LOẠI
INSERT INTO THELOAI VALUES
('TL001', N'Tiểu thuyết', N'Tác phẩm văn học hư cấu, có cốt truyện'),
('TL002', N'Khoa học', N'Sách nghiên cứu, khám phá khoa học'),
('TL003', N'Thiếu nhi', N'Dành cho trẻ em'),
('TL004', N'Lịch sử', N'Tư liệu và sự kiện lịch sử Việt Nam, thế giới'),
('TL005', N'Giáo trình', N'Sách phục vụ giảng dạy và học tập');
GO

--2️. BẢNG TÁC GIẢ
INSERT INTO TACGIA VALUES
('TG001', N'Nguyễn Nhật Ánh', 1955, N'Việt Nam'),
('TG002', N'Stephen Hawking', 1942, N'Anh'),
('TG003', N'J.K. Rowling', 1965, N'Anh'),
('TG004', N'Harper Lee', 1926, N'Mỹ'),
('TG005', N'Trần Văn Nam', 1980, N'Việt Nam');
GO

--3.BẢNG NHÀ XUẤT BẢN
INSERT INTO NHAXUATBAN VALUES
('NXB01', N'NXB Trẻ', N'161B Lý Chính Thắng, Q.3, TP.HCM', '02839316289'),
('NXB02', N'NXB Giáo Dục', N'81 Trần Hưng Đạo, Hà Nội', '02439438978'),
('NXB03', N'NXB Kim Đồng', N'55 Quang Trung, Hà Nội', '02438225566'),
('NXB04', N'NXB Khoa Học', N'24 Nguyễn Du, Hà Nội', '02438252288'),
('NXB05', N'NXB Văn Học', N'65 Nguyễn Du, Hà Nội', '02439432311');
GO

--4️. BẢNG KHO
INSERT INTO KHO VALUES
('K001', N'Kho Chính', N'Tầng trệt - Thư viện trung tâm', 5000),
('K002', N'Kho Phụ 1', N'Tầng 2 - Khu A', 2000),
('K003', N'Kho Sách Thiếu nhi', N'Tầng 1 - Khu B', 1500);
GO

--5️. BẢNG SÁCH
INSERT INTO SACH VALUES
('S001', N'Mắt Biếc', 1990, 85000, 30, 'TL001', 'TG001', 'NXB01', 'K001'),
('S002', N'Lược sử thời gian', 1988, 120000, 20, 'TL002', 'TG002', 'NXB04', 'K002'),
('S003', N'Harry Potter và Hòn đá Phù thủy', 1997, 95000, 25, 'TL003', 'TG003', 'NXB03', 'K003'),
('S004', N'Giết con chim nhại', 1960, 70000, 15, 'TL001', 'TG004', 'NXB05', 'K001'),
('S005', N'Cấu trúc dữ liệu và giải thuật', 2018, 110000, 10, 'TL005', 'TG005', 'NXB02', 'K002');
GO

--6️. BẢNG ĐỘC GIẢ
INSERT INTO DOCGIA VALUES
('DG001', N'Phan Mạnh Quỳnh', '2003-09-12', N'Nam', N'12 Trần Hưng Đạo, Q.1, TP.HCM', '0988777666', 'quynhphan@gmail.com'),
('DG002', N'Lê Thị Lan', '2001-03-22', N'Nữ', N'45 Nguyễn Thị Minh Khai, Q.3, TP.HCM', '0905123456', 'lanle@gmail.com'),
('DG003', N'Nguyễn Văn Hùng', '1999-05-10', N'Nam', N'25 Lê Lợi, TP.HCM', '0912456789', 'hungnguyen@gmail.com'),
('DG004', N'Trần Mai Anh', '2002-07-15', N'Nữ', N'78 Hai Bà Trưng, Q.1, TP.HCM', '0909988776', 'maianh@gmail.com'),
('DG005', N'Đỗ Quốc Tuấn', '2000-12-01', N'Nam', N'92 Lý Tự Trọng, Q.1, TP.HCM', '0977333444', 'tuando@gmail.com');
GO

--7. BẢNG NHÂN VIÊN
INSERT INTO NHANVIEN VALUES
('NV001', N'Nguyễn Thị Hạnh', N'Nữ', N'Thủ thư', '2020-01-15', 9000000),
('NV002', N'Trần Văn Bình', N'Nam', N'Quản lý kho', '2019-06-10', 12000000),
('NV003', N'Lê Hoàng Nam', N'Nam', N'Nhân viên mượn trả', '2021-03-05', 8500000),
('NV004', N'Phạm Ngọc Anh', N'Nữ', N'Trợ lý thủ thư', '2022-09-20', 8000000),
('NV005', N'Nguyễn Văn Lợi', N'Nam', N'Kế toán', '2018-07-01', 10000000);
GO
--8. BẢNG PHIẾU MƯỢN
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
GO
--9.BẢNG PHIẾU TRẢ 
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
GO
--10. BẢNG PHIẾU PHẠT
INSERT INTO PHIEUPHAT VALUES
('PP001', 'PT002', N'Sách bị rách nhẹ bìa', 20000),
('PP002', 'PT004', N'Sách bị ướt nhẹ', 30000),
('PP003', 'PT006', N'Trả sách trễ hạn', 15000),
('PP004', 'PT008', N'Sách mất trang', 50000);
GO
--11. BẢNG HÓA ĐƠN 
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
GO
--12. BẢNG CHI TIẾT HÓA ĐƠN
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

--- Thiết lập các ràng buộc check, unique, default
-----------------------------
-- 1. BẢNG THELOAI
-----------------------------
ALTER TABLE THELOAI
ADD CONSTRAINT UQ_THELOAI_TENTL UNIQUE (TENTL),
    CONSTRAINT CK_THELOAI_MOTA CHECK (LEN(MOTA) > 0);

-----------------------------
-- 2. BẢNG TACGIA
-----------------------------
ALTER TABLE TACGIA
ADD CONSTRAINT UQ_TACGIA_TENTG UNIQUE (TENTG),
    CONSTRAINT CK_TACGIA_NAMSINH CHECK (NAMSINH BETWEEN 1800 AND YEAR(GETDATE())),
    CONSTRAINT DF_TACGIA_QUOCTICH DEFAULT N'Việt Nam' FOR QUOCTICH;

-----------------------------
-- 3. BẢNG NHAXUATBAN
-----------------------------
ALTER TABLE NHAXUATBAN
ADD CONSTRAINT UQ_NHAXUATBAN_TEN UNIQUE (TENNXB),
    CONSTRAINT UQ_NHAXUATBAN_SDT UNIQUE (SDT),
    CONSTRAINT CK_NHAXUATBAN_SDT CHECK (LEN(SDT) >= 8),
    CONSTRAINT DF_NHAXUATBAN_DIACHI DEFAULT N'Chưa cập nhật' FOR DIACHI;

-----------------------------
-- 4. BẢNG KHO
-----------------------------
ALTER TABLE KHO
ADD CONSTRAINT UQ_KHO_TEN UNIQUE (TENKHO),
    CONSTRAINT CK_KHO_SUCCHUA CHECK (SUCCHUA > 0),
    CONSTRAINT DF_KHO_VITRI DEFAULT N'Chưa xác định' FOR VITRI;

-----------------------------
-- 5. BẢNG SACH
-----------------------------
ALTER TABLE SACH
ADD CONSTRAINT CK_SACH_GIA CHECK (GIA >= 0),
    CONSTRAINT CK_SACH_SOLUONG CHECK (SOLUONG >= 0),
    CONSTRAINT CK_SACH_NAMXB CHECK (NAMXB BETWEEN 1800 AND YEAR(GETDATE())),
    CONSTRAINT UQ_SACH_TENNXB UNIQUE (TENSACH, MANXB),
    CONSTRAINT DF_SACH_SOLUONG DEFAULT 0 FOR SOLUONG;

-----------------------------
-- 6. BẢNG DOCGIA
-----------------------------
ALTER TABLE DOCGIA
ADD CONSTRAINT CK_DOCGIA_PHAI CHECK (PHAI IN (N'Nam', N'Nữ')),
    CONSTRAINT CK_DOCGIA_NGAYSINH CHECK (YEAR(NGAYSINH) <= YEAR(GETDATE()) - 10),
    CONSTRAINT UQ_DOCGIA_SDT UNIQUE (SDT),
    CONSTRAINT UQ_DOCGIA_EMAIL UNIQUE (EMAIL),
    CONSTRAINT DF_DOCGIA_PHAI DEFAULT N'Nam' FOR PHAI;

-----------------------------
-- 7. BẢNG NHANVIEN
-----------------------------
ALTER TABLE NHANVIEN
ADD CONSTRAINT CK_NHANVIEN_PHAI CHECK (PHAI IN (N'Nam', N'Nữ')),
    CONSTRAINT CK_NHANVIEN_LUONG CHECK (LUONG > 0),
    CONSTRAINT UQ_NHANVIEN_HOTEN UNIQUE (HOTEN, NGAYVAOLAM),
    CONSTRAINT DF_NHANVIEN_CHUCVU DEFAULT N'Nhân viên' FOR CHUCVU;

-----------------------------
-- 8. BẢNG PHIEUMUON
-----------------------------
ALTER TABLE PHIEUMUON
ADD CONSTRAINT CK_PHIEUMUON_NGAY CHECK (NGAYMUON <= HANTRA),
    CONSTRAINT DF_PHIEUMUON_NGAYMUON DEFAULT GETDATE() FOR NGAYMUON;

-----------------------------
-- 9. BẢNG PHIEUTRA
-----------------------------
ALTER TABLE PHIEUTRA
ADD CONSTRAINT CK_PHIEUTRA_NGAY CHECK (NGAYTRA >= '2000-01-01'),
    CONSTRAINT DF_PHIEUTRA_TINHTRANG DEFAULT N'Bình thường' FOR TINHTRANG;

-----------------------------
-- 10. BẢNG PHIEUPHAT
-----------------------------
ALTER TABLE PHIEUPHAT
ADD CONSTRAINT CK_PHIEUPHAT_TIEN CHECK (TIENPHAT >= 0),
    CONSTRAINT DF_PHIEUPHAT_TIEN DEFAULT 0 FOR TIENPHAT;

-----------------------------
-- 11. BẢNG HOADON
-----------------------------
ALTER TABLE HOADON
ADD CONSTRAINT CK_HOADON_TONGTIEN CHECK (TONGTIEN >= 0),
    CONSTRAINT DF_HOADON_NGAYLAP DEFAULT GETDATE() FOR NGAYLAP,
    CONSTRAINT UQ_HOADON UNIQUE (MADG, NGAYLAP);

-----------------------------
-- 12. BẢNG CHITIET_HOADON
-----------------------------
ALTER TABLE CHITIET_HOADON
ADD CONSTRAINT CK_CTHD_SOLUONG CHECK (SOLUONG > 0),
    CONSTRAINT CK_CTHD_DONGIA CHECK (DONGIA >= 0),
    CONSTRAINT DF_CTHD_SOLUONG DEFAULT 1 FOR SOLUONG;
GO



----------------------------------------
------------CHUONG2 CUA HOANG-----------
----------------------------------------

----PROCEDURE-------
-- AUTOMATIC-- update 
CREATE PROCEDURE sp_ThemPhieuMuon
    @MAPM CHAR(5), @MADG CHAR(5), @MANV CHAR(5), @MASACH CHAR(5)
AS
BEGIN
    INSERT INTO PHIEUMUON VALUES (@MAPM, @MADG, @MANV, @MASACH, GETDATE(), DATEADD(DAY,7,GETDATE()));
    UPDATE SACH SET SOLUONG = SOLUONG - 1 WHERE MASACH = @MASACH;
END; 

-----FUNCTION------
---Tổng tiền phạt của độc giả-----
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
---gọi ra---
SELECT dbo.fn_TongTienPhat('DG001');
-----Trigger----
---Thêm phiếu trả tự động update kho sách---
CREATE TRIGGER trg_TraSach
ON PHIEUTRA
AFTER INSERT
AS
BEGIN
    UPDATE SACH
    SET SOLUONG = SOLUONG + 1
    WHERE MASACH IN (SELECT MASACH FROM PHIEUMUON WHERE MAPM IN (SELECT MAPM FROM INSERTED));
END;
---CURSOR---
---Thống kê đọc giả trễ hạn---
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
----TRANSASTION----
----phiếu mượn error sl trong kho vẫn giữ nguyên---
-- BẮT ĐẦU GIAO DỊCH
BEGIN TRANSACTION
    BEGIN TRY
        -- 1️ Thêm phiếu mượn mới
        INSERT INTO PHIEUMUON (MAPM, MADG, MANV, MASACH, NGAYMUON, HANTRA)
        VALUES ('PM011', 'DG002', 'NV003', 'S003', GETDATE(), DATEADD(DAY, 7, GETDATE()));

        -- 2️ Giảm số lượng sách trong kho
        UPDATE SACH
        SET SOLUONG = SOLUONG - 1
        WHERE MASACH = 'S003';

        -- 3️ Kiểm tra: nếu số lượng sách < 0 thì phát sinh lỗi
        IF (SELECT SOLUONG FROM SACH WHERE MASACH = 'S003') < 0
        BEGIN
            RAISERROR (N'Số lượng sách không đủ để mượn!', 16, 1);
        END

        -- 4️ Nếu mọi thứ đều OK → xác nhận giao dịch
        COMMIT TRANSACTION;
        PRINT N' Mượn sách thành công, giao dịch đã được lưu.';

    END TRY
    BEGIN CATCH
        -- Nếu có lỗi → hủy toàn bộ giao dịch
        ROLLBACK TRANSACTION;
        PRINT N'Giao dịch thất bại, dữ liệu đã được hoàn tác.';
        PRINT ERROR_MESSAGE();  -- Hiển thị thông báo lỗi chi tiết
    END CATCH;
GO

-----chương 2 cua THANH TRUC -------------
------------------------------------------
------------------------------------------


--1.Khi độc giả mượn sách, ta thêm một dòng vào PHIEUMUON (Procedure)
CREATE PROCEDURE SP_ThemPhieuMuon
    @MAPM CHAR(5),
    @MADG CHAR(5),
    @MANV CHAR(5),
    @MASACH CHAR(5),
    @NGAYMUON DATE,
    @HANTRA DATE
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
--- GOI THU --- 
EXEC SP_ThemPhieuMuon 'PM011', 'DG001', 'NV003', 'S001', '2024-06-01', '2024-06-15';

--2.Trả về tổng THANHTIEN từ CHITIET_HOADON theo mã hóa đơn (Function)
CREATE FUNCTION FN_TongTienHoaDon (@MAHD CHAR(5))
RETURNS MONEY
AS
BEGIN
    DECLARE @Tong MONEY;
    SELECT @Tong = SUM(THANHTIEN)
    FROM CHITIET_HOADON
    WHERE MAHD = @MAHD;

    RETURN ISNULL(@Tong, 0);
END;
GO
---KQ---
SELECT dbo.FN_TongTienHoaDon('HD004') AS TongTien;

--3.Khi thêm 1 dòng vào CHITIET_HOADON, số lượng sách trong SACH sẽ giảm (Trigger)
CREATE TRIGGER TRG_GiamSoLuongSach
ON CHITIET_HOADON
AFTER INSERT
AS
BEGIN
    UPDATE s
    SET s.SOLUONG = s.SOLUONG - i.SOLUONG
    FROM SACH AS s
    INNER JOIN inserted AS i ON s.MASACH = i.MASACH;

    PRINT N'Đã cập nhật lại số lượng sách trong kho!';
END;
GO
---KQ---
INSERT INTO CHITIET_HOADON (MAHD, MASACH, SOLUONG, DONGIA)
VALUES ('HD010', 'S005', 1, 110000);
--4.Duyệt toàn bộ bảng HOADON, tính tổng tiền mỗi hóa đơn bằng Function(Cursor)
DECLARE @MAHD CHAR(5), @TongTien MONEY;

DECLARE cur_HoaDon CURSOR FOR
SELECT MAHD FROM HOADON;

OPEN cur_HoaDon;
FETCH NEXT FROM cur_HoaDon INTO @MAHD;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @TongTien = dbo.FN_TongTienHoaDon(@MAHD);
    PRINT N'Hóa đơn ' + @MAHD + N' có tổng tiền: ' + CAST(@TongTien AS NVARCHAR(20)) + N' đồng.';
    FETCH NEXT FROM cur_HoaDon INTO @MAHD;
END

CLOSE cur_HoaDon;
DEALLOCATE cur_HoaDon;
GO
--5
-- Xem số lượng sách trước khi chạy Transaction
BEGIN TRANSACTION;

    UPDATE SACH
    SET SOLUONG = SOLUONG - 1
    WHERE MASACH = 'S001';

    IF @@ERROR <> 0
    BEGIN
        ROLLBACK TRANSACTION;
        PRINT N' Cập nhật thất bại, dữ liệu đã được hoàn tác!';
    END
    ELSE
    BEGIN
        COMMIT TRANSACTION;
        PRINT N' Cập nhật thành công, giao dịch đã được lưu!';
    END;
GO

-- Kiểm tra lại
SELECT MASACH, TENSACH, SOLUONG FROM SACH WHERE MASACH = 'S001';

----------------------------------------
------------CHUONG2 CUA KHA-------------
----------------------------------------

--1.Thêm độc giả mới, kiểm tra trùng SĐT trước khi chèn.
CREATE PROCEDURE sp_ThemDocGia
    @MADG CHAR(5) = NULL,        -- nếu NULL, DB sẽ tự sinh (nếu triển khai)
    @HoTen NVARCHAR(100),
    @GioiTinh NVARCHAR(5),
    @NgaySinh DATE = NULL,
    @DiaChi NVARCHAR(200) = NULL,
    @SDT VARCHAR(15),
    @Email VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra SĐT trùng
    IF EXISTS (SELECT 1 FROM DOCGIA WHERE SDT = @SDT)
    BEGIN
        RAISERROR(N'Số điện thoại đã tồn tại', 16, 1);
        RETURN;
    END

    -- Sinh mã nếu cần (ví dụ DG011)
    IF @MADG IS NULL
    BEGIN
        -- Lấy mã lớn nhất hiện có, +1; đơn giản minh họa
        DECLARE @max CHAR(5);
        SELECT @max = MAX(MADG) FROM DOCGIA;
        -- TODO: logic sinh mã an toàn (preferrably bằng sequence)
        -- ở đây giả sử mã dạng 'DG' + RIGHT('000' + CAST(num AS VARCHAR),3)
        -- Để đơn giản bỏ qua chi tiết => caller cung cấp MADG hoặc dùng identity table
        SET @MADG = 'DG' + RIGHT('000' + CAST(ISNULL(CAST(SUBSTRING(@max,3,3) AS INT),0)+1 AS VARCHAR),3);
    END

    INSERT INTO DOCGIA(MADG, HOTEN, NGAYSINH, PHAI, DIACHI, SDT, EMAIL, NGAYDANGKY)
    VALUES (@MADG, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @SDT, @Email, GETDATE());
END;
--Kiểm tra tồn tại SĐT để tránh lỗi dữ liệu.
--Nếu cần, có thể chuyển sang sử dụng SEQUENCE hoặc bảng hỗ trợ sinh mã để tránh tranh chấp concurrency.

--2.Trả về tổng tiền của một hóa đơn.
CREATE FUNCTION FN_TongTienHoaDon (@MAHD CHAR(5))
RETURNS MONEY
AS
BEGIN
    DECLARE @Tong MONEY;
    SELECT @Tong = SUM(THANHTIEN) FROM CHITIET_HOADON WHERE MAHD = @MAHD;
    RETURN ISNULL(@Tong, 0);
END;
--Dùng trong báo cáo, trigger, view tổng hợp.
--Trả về 0 nếu không có dòng chi tiết.

--3.Tự động giảm SOLUONG trong SACH khi có dòng bán (CHITIET_HOADON) được thêm.
CREATE TRIGGER TRG_GiamSoLuongSach
ON CHITIET_HOADON
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE s
    SET s.SOLUONG = s.SOLUONG - i.SOLUONG
    FROM SACH s
    JOIN INSERTED i ON s.MASACH = i.MASACH;
END;
--Giảm trực tiếp theo SOLUONG trong inserted.
--Nên có kiểm tra để tránh âm (có thể bổ sung trước khi commit hoặc biến trigger thành INSTEAD OF để xử lý phức tạp).

--4.Duyệt danh sách phiếu mượn quá hạn và xuất thông báo/log.
DECLARE cur_TreHan CURSOR FOR
SELECT MADG, HANTRA
FROM PHIEUMUON
WHERE HANTRA < GETDATE();

OPEN cur_TreHan;
DECLARE @MADG CHAR(5), @HANTRA DATE;

FETCH NEXT FROM cur_TreHan INTO @MADG, @HANTRA;
WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT N'Độc giả ' + @MADG + N' đã trễ hạn trả sách từ ' + CONVERT(VARCHAR(10), @HANTRA, 120);
    FETCH NEXT FROM cur_TreHan INTO @MADG, @HANTRA;
END;
CLOSE cur_TreHan;
DEALLOCATE cur_TreHan;
--Cursor dùng cho thao tác tuần tự, báo cáo. Với khối lượng lớn nên chuyển sang set-based query để performance.

--5.Thực hiện mượn sách: thêm PHIEUMUON và giảm SACH.SOLUONG. Nếu SOLUONG insufficient → rollback.
BEGIN TRANSACTION;
BEGIN TRY
    DECLARE @MAPM CHAR(5) = 'PM011';
    DECLARE @MADG CHAR(5) = 'DG002';
    DECLARE @MANV CHAR(5) = 'NV003';
    DECLARE @MASACH CHAR(5) = 'S003';

    -- 1. Kiểm tra tồn tại sách & số lượng
    IF NOT EXISTS (SELECT 1 FROM SACH WHERE MASACH = @MASACH)
    BEGIN
        RAISERROR(N'Sách không tồn tại', 16, 1);
    END

    IF (SELECT SOLUONG FROM SACH WHERE MASACH = @MASACH) < 1
    BEGIN
        RAISERROR(N'Số lượng sách không đủ để mượn', 16, 1);
    END

    -- 2. Thêm phiếu mượn
    INSERT INTO PHIEUMUON (MAPM, MADG, MANV, MASACH, NGAYMUON, HANTRA)
    VALUES (@MAPM, @MADG, @MANV, @MASACH, GETDATE(), DATEADD(DAY, 14, GETDATE()));

    -- 3. Cập nhật tồn kho
    UPDATE SACH SET SOLUONG = SOLUONG - 1 WHERE MASACH = @MASACH;

    COMMIT TRANSACTION;
    PRINT N'Mượn sách thành công.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT N'Giao dịch thất bại: ' + ERROR_MESSAGE();
END CATCH;
--Sử dụng TRY/CATCH để xử lý lỗi và rollback toàn bộ giao dịch, đảm bảo tính nhất quán.

----------------------------------------
------------CHUONG 2 CUA MINH-------------
----------------------------------------
--1. PROCEDURE: Nhập sách mới vào kho. Thủ tục giúp thêm sách mới vào bảng SACH. Nếu mã sách đã tồn tại → báo lỗi.
--Xem trước: S011 và S012 có trong bảng SACH chưa?
SELECT MASACH, TENSACH, NAMXB, GIA, SOLUONG, MATL, MATG, MANXB, MAKHO
FROM SACH
WHERE MASACH IN ('S011', 'S012');
--Gọi thủ tục sp_ThemSach
CREATE PROCEDURE sp_ThemSach
	@MASACH CHAR(5),
	@TENSACH NVARCHAR(200),
	@NAMXB INT,
	@GIA MONEY,
	@SOLUONG INT,
	@MATL CHAR(5),
	@MATG CHAR(5),
	@MANXB CHAR(5),
	@MAKHO CHAR(5)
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
-- 3. Gọi thủ tục thêm sách mới
EXEC sp_ThemSach 'S011', N'Sách luyện thi CNTT', 2024, 95000, 10, 'TL005', 'TG005', 'NXB02', 'K001';
EXEC sp_ThemSach 'S012', N'Màu của nước', 2021, 120000, 25, 'TL001', 'TG005', 'NXB02', 'K001';
-- 4. Xem lại sau khi thêm sách
SELECT MASACH, TENSACH, NAMXB, GIA, SOLUONG, MATL, MATG, MANXB, MAKHO
FROM SACH
WHERE MASACH IN ('S011', 'S012');

-- 5. Thử thêm trùng để thấy thông báo lỗi "Mã sách đã tồn tại!"
EXEC sp_ThemSach 
	'S011', N'Sách luyện thi CNTT', 2024, 95000, 10, 'TL005', 'TG005', 'NXB02', 'K001';

DROP PROCEDURE sp_ThemSach;
GO

--Chạy lệnh này trước:
DELETE FROM SACH WHERE MASACH IN ('S011', 'S012');
--Kiểm tra lại:
SELECT * FROM SACH WHERE MASACH IN ('S011', 'S012');

--2. FUNCTION: Tính tổng tiền hóa đơn theo độc giả
CREATE FUNCTION fn_TongTienTheoDocGia(@MADG CHAR(5))
RETURNS MONEY
AS
BEGIN
DECLARE @Tong MONEY;
SELECT @Tong = SUM(TONGTIEN)
FROM HOADON
WHERE MADG = @MADG;

RETURN ISNULL(@Tong, 0);
END;
GO
-- SHOW KẾT QUẢ HÀM fn_TongTienTheoDocGia
SELECT 
d.MADG        AS N'Mã độc giả',
d.HOTEN       AS N'Họ tên',
dbo.fn_TongTienTheoDocGia(d.MADG) AS N'tổng tiền hóa đơn theo độc giả'
FROM DOCGIA d
WHERE d.MADG IN ('DG001', 'DG002', 'DG003');

--3. Trigger: Không cho xóa sách nếu còn xuất hiện trong CHITIET_HOADON
CREATE TRIGGER trg_KhongXoaSachDaBan
ON SACH
INSTEAD OF DELETE
AS
BEGIN
-- Nếu sách cần xóa đang tồn tại trong CHITIET_HOADON thì không cho xóa
IF EXISTS (
	SELECT 1
	FROM CHITIET_HOADON c
	JOIN DELETED d ON c.MASACH = d.MASACH
)
BEGIN
	PRINT N'Không thể xóa sách vì đã có trong hóa đơn bán!';
	RETURN;
END

-- Ngược lại cho phép xóa
DELETE FROM SACH
WHERE MASACH IN (SELECT MASACH FROM DELETED);

PRINT N'Đã xóa sách thành công!';
END;
GO

-- DEMO TRIGGER: trg_KhongXoaSachDaBan
-- 1. Trường hợp KHÔNG cho xóa: sách đã xuất hiện trong CHITIET_HOADON
-- Ví dụ: sách S001 đã nằm trong CHITIET_HOADON
-- 1.1. Xem thông tin sách S001 trước khi xóa
SELECT MASACH, TENSACH, SOLUONG
FROM SACH
WHERE MASACH = 'S001';
	
-- 1.2. Thử xóa S001
DELETE FROM SACH
WHERE MASACH = 'S001';
	
-- 1.3. Xem lại S001 sau khi DELETE (vẫn còn vì trigger chặn)
SELECT MASACH, TENSACH, SOLUONG	
FROM SACH
WHERE MASACH = 'S001';

-- 2. Trường hợp ĐƯỢC phép xóa: sách chưa từng bán trong CHITIET_HOADON
-- Giả sử S011 mới thêm ở demo 1, chưa xuất hiện trong CHITIET_HOADON

-- 2.1. Xem S011 trước khi xóa
SELECT MASACH, TENSACH, SOLUONG
FROM SACH
WHERE MASACH = 'S011';

-- 2.2. Xóa S011 (sách này chưa có trong hóa đơn, trigger sẽ cho xóa)
DELETE FROM SACH
WHERE MASACH = 'S011';

-- 2.3. Xem lại sau khi xóa (S011 biến mất)
SELECT MASACH, TENSACH, SOLUONG
FROM SACH
WHERE MASACH = 'S011';

--4. Cursor: Thống kê tổng tiền hóa đơn theo tháng. Duyệt từng tháng và in ra tổng doanh thu tương ứng.
DECLARE cur_DoanhThu CURSOR FOR
SELECT MONTH(NGAYLAP) AS Thang, SUM(TONGTIEN) AS TongTien
FROM HOADON
GROUP BY MONTH(NGAYLAP)
ORDER BY Thang;

OPEN cur_DoanhThu;
DECLARE @Thang INT, @TongTien MONEY;

FETCH NEXT FROM cur_DoanhThu INTO @Thang, @TongTien;
WHILE @@FETCH_STATUS = 0
BEGIN
PRINT N'Tháng ' + CAST(@Thang AS NVARCHAR(2)) + N': Tổng doanh thu = ' + CAST(@TongTien AS NVARCHAR(20)) + N' đồng';
FETCH NEXT FROM cur_DoanhThu INTO @Thang, @TongTien;
END;

CLOSE cur_DoanhThu;
DEALLOCATE cur_DoanhThu;
GO

-- 5. Transaction: Xử lý mượn sách – kiểm tra lỗi tồn kho. Nếu số lượng sách không đủ → rollback lại, tránh mất dữ liệu.
-- 5.1. Xem số lượng sách S002 trước khi mượn
SELECT MASACH, TENSACH, SOLUONG
FROM SACH
WHERE MASACH = 'S002';
-- 5.2. Giao dịch mượn 2 cuốn S002
BEGIN TRANSACTION
	BEGIN TRY
		DECLARE @MASACH CHAR(5) = 'S002';

		UPDATE SACH
		SET SOLUONG = SOLUONG - 2
		WHERE MASACH = @MASACH;

		IF (SELECT SOLUONG FROM SACH WHERE MASACH = @MASACH) < 0
		BEGIN
			RAISERROR(N'Sách trong kho không đủ!', 16, 1);
		END

		COMMIT TRANSACTION;
		PRINT N'Mượn sách thành công.';
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION;
		PRINT N'Giao dịch bị hủy: ' + ERROR_MESSAGE();
	END CATCH;
GO
-- 5.3. Xem số lượng sách S002 sau khi mượn
SELECT MASACH, TENSACH, SOLUONG
FROM SACH
WHERE MASACH = 'S002';
------------------------------------
--------DEMO CHƯƠNG 4 của Minh------
------------------------------------
--Tạo form ĐĂNG NHẬP
--------------------------------------------------
-- 1. Thêm cột tài khoản / mật khẩu cho bảng NHANVIEN
--------------------------------------------------
IF COL_LENGTH('NHANVIEN', 'TAIKHOAN') IS NULL
BEGIN
    ALTER TABLE NHANVIEN
    ADD TAIKHOAN NVARCHAR(50) NULL;
END;
GO

IF COL_LENGTH('NHANVIEN', 'MATKHAU') IS NULL
BEGIN
    ALTER TABLE NHANVIEN
    ADD MATKHAU NVARCHAR(50) NULL;
END;
GO

--------------------------------------------------
-- 2. Tạo 1 tài khoản để đăng nhập
--------------------------------------------------
CREATE TABLE TAIKHOAN
(
    ID INT IDENTITY PRIMARY KEY,
    TaiKhoan NVARCHAR(50) UNIQUE NOT NULL,
    MatKhau  NVARCHAR(50) NOT NULL,
    HoTen    NVARCHAR(100) NOT NULL
);
GO
INSERT INTO TAIKHOAN(TaiKhoan, MatKhau, HoTen)
VALUES ('admin', '123', N'Quản trị hệ thống');

--2.1. Tạo (hoặc giữ) 1 tài khoản admin trong bảng TAIKHOAN
IF NOT EXISTS (SELECT 1 FROM TAIKHOAN WHERE TaiKhoan = 'admin')
BEGIN
    INSERT INTO TAIKHOAN(TaiKhoan, MatKhau, HoTen)
    VALUES ('admin', '123', N'Quản trị hệ thống');
END
GO
--2.2. Sửa procedure sp_NhanVien_Login để đọc từ bảng TAIKHOAN
USE QL_THUVIEN;
GO

IF OBJECT_ID('dbo.sp_NhanVien_Login', 'P') IS NOT NULL
    DROP PROC dbo.sp_NhanVien_Login;
GO

CREATE PROC dbo.sp_NhanVien_Login
    @TaiKhoan NVARCHAR(50),
    @MatKhau  NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT HoTen, TaiKhoan
    FROM TAIKHOAN
    WHERE TaiKhoan = @TaiKhoan
      AND MatKhau  = @MatKhau;
END;
GO
--------------------------------------------------
-- 2.3. Thủ tục đăng nhập (phần này đăng nhập cho tài khoản nhân viên)
--------------------------------------------------
IF OBJECT_ID('sp_NhanVien_Login', 'P') IS NOT NULL
    DROP PROC sp_NhanVien_Login;
GO

CREATE PROC sp_NhanVien_Login
    @TaiKhoan NVARCHAR(50),
    @MatKhau  NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MANV, HOTEN, TAIKHOAN
    FROM NHANVIEN
    WHERE TAIKHOAN = @TaiKhoan
      AND MATKHAU  = @MatKhau;
END;
GO
--------------------------------------------------
-- 4. Thủ tục tạo tài khoản mới cho nhân viên
--------------------------------------------------
IF OBJECT_ID('sp_NhanVien_Create', 'P') IS NOT NULL
    DROP PROC sp_NhanVien_Create;
GO

CREATE PROC sp_NhanVien_Create
    @MaNV     CHAR(5),
    @TaiKhoan NVARCHAR(50),
    @MatKhau  NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- kiểm tra nhân viên có tồn tại không
    IF NOT EXISTS (SELECT 1 FROM NHANVIEN WHERE MANV = @MaNV)
    BEGIN
        RAISERROR(N'Mã nhân viên không tồn tại', 16, 1);
        RETURN;
    END

    -- kiểm tra tài khoản đã dùng chưa
    IF EXISTS (SELECT 1 FROM NHANVIEN WHERE TAIKHOAN = @TaiKhoan)
    BEGIN
        RAISERROR(N'Tài khoản đã tồn tại', 16, 1);
        RETURN;
    END

    UPDATE NHANVIEN
    SET TAIKHOAN = @TaiKhoan,
        MATKHAU  = @MatKhau
    WHERE MANV = @MaNV;
END;
GO
--------------------------------------------------
-- 5. Thủ tục đổi mật khẩu
--------------------------------------------------
IF OBJECT_ID('sp_NhanVien_ChangePassword', 'P') IS NOT NULL
    DROP PROC sp_NhanVien_ChangePassword;
GO

CREATE PROC sp_NhanVien_ChangePassword
    @TaiKhoan   NVARCHAR(50),
    @MatKhauCu  NVARCHAR(50),
    @MatKhauMoi NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM NHANVIEN
        WHERE TAIKHOAN = @TaiKhoan
          AND MATKHAU  = @MatKhauCu
    )
    BEGIN
        RAISERROR(N'Tài khoản hoặc mật khẩu cũ không đúng', 16, 1);
        RETURN;
    END

    UPDATE NHANVIEN
    SET MATKHAU = @MatKhauMoi
    WHERE TAIKHOAN = @TaiKhoan;
END;
GO

INSERT INTO DOCGIA VALUES
('DG006', N'Võ Minh Khang', '2003-11-20', N'Nam', N'150 Nguyễn Văn Cừ, Q.5, TP.HCM', '0903456721', 'khangvo@gmail.com'),
('DG007', N'Phạm Thùy Dung', '2002-04-18', N'Nữ', N'32 Nguyễn Kiệm, Q.Phú Nhuận, TP.HCM', '0938876123', 'dungpham@gmail.com'),
('DG008', N'Lý Hoàng Phúc', '2001-01-27', N'Nam', N'27 Thành Thái, Q.10, TP.HCM', '0981123456', 'phuclh@gmail.com'),
('DG009', N'Ngô Gia Hân', '2004-06-02', N'Nữ', N'55 Tô Hiến Thành, Q.10, TP.HCM', '0917765432', 'hanngo@gmail.com'),
('DG010', N'Hoàng Nhật Minh', '2000-09-09', N'Nam', N'21 Bạch Đằng, Q.Bình Thạnh, TP.HCM', '0976654321', 'minhhoang@gmail.com'),
('DG011', N'Đinh Thị Mỹ Linh', '2003-12-12', N'Nữ', N'88 Lê Trọng Tấn, Q.Tân Phú, TP.HCM', '0965123456', 'linhdtm@gmail.com'),
('DG012', N'Bùi Thanh Tùng', '1999-08-30', N'Nam', N'24 Cách Mạng Tháng 8, Q.3, TP.HCM', '0908899776', 'tungbui@gmail.com'),
('DG013', N'Nguyễn Hoài Thương', '2004-02-14', N'Nữ', N'11 Phạm Văn Đồng, Q.Thủ Đức, TP.HCM', '0937333555', 'thuongnh@gmail.com'),
('DG014', N'Trần Hữu Phước', '2001-10-25', N'Nam', N'60 Trần Não, TP.Thủ Đức, TP.HCM', '0983221144', 'phuoctran@gmail.com'),
('DG015', N'Lâm Khánh Vy', '2002-05-08', N'Nữ', N'19 Lê Đức Thọ, Q.Gò Vấp, TP.HCM', '0909142233', 'vylam@gmail.com'),
('DG016', N'Phan Tấn Lộc', '2000-03-11', N'Nam', N'120 Điện Biên Phủ, Q.Bình Thạnh, TP.HCM', '0975123988', 'locpt@gmail.com'),
('DG017', N'Đào Thị Ngọc Bích', '2003-01-19', N'Nữ', N'75 Quang Trung, Q.Gò Vấp, TP.HCM', '0938866775', 'bichdao@gmail.com'),
('DG018', N'Lê Minh Trí', '1998-07-07', N'Nam', N'40 Nguyễn Đình Chiểu, Q.3, TP.HCM', '0912233445', 'trimle@gmail.com'),
('DG019', N'Tạ Như Ý', '2004-09-23', N'Nữ', N'33 Nguyễn Sơn, Q.Tân Phú, TP.HCM', '0906778899', 'ytnhu@gmail.com'),
('DG020', N'Đỗ Nhật Hào', '2002-12-05', N'Nam', N'14 Pasteur, Q.1, TP.HCM', '0988456677', 'haodo@gmail.com');
GO

--TẠO 4 STORED PROCEDURE vào Frm_DocGia
--Form1 yêu cầu 4 proc:
--sp_DocGia_SelectAll
--sp_DocGia_Insert
--sp_DocGia_Update
--sp_DocGia_Delete
-- XÓA PROC CŨ (nếu có)
-- 1. Lấy danh sách độc giả
IF OBJECT_ID('sp_DocGia_SelectAll') IS NOT NULL
    DROP PROCEDURE sp_DocGia_SelectAll;
GO

CREATE PROCEDURE sp_DocGia_SelectAll
AS
BEGIN
    SELECT MADG, HOTEN, NGAYSINH, PHAI, DIACHI, SDT, EMAIL
    FROM DOCGIA;
END;
GO

-- 2. Thêm độc giả
IF OBJECT_ID('sp_DocGia_Insert') IS NOT NULL
    DROP PROCEDURE sp_DocGia_Insert;
GO

CREATE PROCEDURE sp_DocGia_Insert
    @MaDG   CHAR(5),
    @HoTen  NVARCHAR(100),
    @NgaySinh DATE,
    @Phai   NVARCHAR(5),
    @DiaChi NVARCHAR(200),
    @SDT    VARCHAR(15),
    @Email  VARCHAR(100)
AS
BEGIN
    INSERT INTO DOCGIA(MADG, HOTEN, NGAYSINH, PHAI, DIACHI, SDT, EMAIL)
    VALUES (@MaDG, @HoTen, @NgaySinh, @Phai, @DiaChi, @SDT, @Email);
END;
GO

-- 3. Cập nhật độc giả
IF OBJECT_ID('sp_DocGia_Update') IS NOT NULL
    DROP PROCEDURE sp_DocGia_Update;
GO

CREATE PROCEDURE sp_DocGia_Update
    @MaDG   CHAR(5),
    @HoTen  NVARCHAR(100),
    @NgaySinh DATE,
    @Phai   NVARCHAR(5),
    @DiaChi NVARCHAR(200),
    @SDT    VARCHAR(15),
    @Email  VARCHAR(100)
AS
BEGIN
    UPDATE DOCGIA
    SET HOTEN    = @HoTen,
        NGAYSINH = @NgaySinh,
        PHAI     = @Phai,
        DIACHI   = @DiaChi,
        SDT      = @SDT,
        EMAIL    = @Email
    WHERE MADG   = @MaDG;
END;
GO

-- 4. Xóa độc giả
IF OBJECT_ID('sp_DocGia_Delete') IS NOT NULL
    DROP PROCEDURE sp_DocGia_Delete;
GO

CREATE PROCEDURE sp_DocGia_Delete
    @MaDG CHAR(5)
AS
BEGIN
    DELETE FROM DOCGIA WHERE MADG = @MaDG;
END;
GO
--FUNCTION: fn_TongTienTheoDocGia(@MADG) dùng bảng HOADON(TONGTIEN, MADG)
IF OBJECT_ID('fn_TongTienTheoDocGia', 'FN') IS NOT NULL
    DROP FUNCTION fn_TongTienTheoDocGia;
GO

CREATE FUNCTION fn_TongTienTheoDocGia(@MADG CHAR(5))
RETURNS MONEY
AS
BEGIN
    DECLARE @Tong MONEY;

    SELECT @Tong = SUM(TONGTIEN)
    FROM HOADON
    WHERE MADG = @MADG;

    RETURN ISNULL(@Tong, 0);
END;
GO


--DEMO NHÂN VIÊN
INSERT INTO NHANVIEN VALUES
('NV006', N'Võ Thị Thu Hà', N'Nữ', N'Nhân viên thủ thư', '2020-08-12', 7800000),
('NV007', N'Đỗ Văn Minh', N'Nam', N'Nhân viên kỹ thuật', '2019-11-03', 9500000),
('NV008', N'Phan Thị Mỹ Dung', N'Nữ', N'Nhân viên mượn trả', '2021-04-18', 8200000),
('NV009', N'Hoàng Anh Tuấn', N'Nam', N'Bảo vệ thư viện', '2018-12-22', 7000000),
('NV010', N'Lý Thị Hương', N'Nữ', N'Trợ lý thủ thư', '2022-02-25', 7900000),

('NV011', N'Nguyễn Chí Công', N'Nam', N'Quản lý kho', '2019-09-14', 11800000),
('NV012', N'Trần Ngọc Thùy', N'Nữ', N'Nhân viên thống kê', '2020-06-30', 8800000),
('NV013', N'Đặng Quốc Bảo', N'Nam', N'Nhân viên mượn trả', '2021-10-17', 8300000),
('NV014', N'Lê Thanh Thảo', N'Nữ', N'Thủ thư', '2020-03-08', 9100000),
('NV015', N'Bùi Văn Hậu', N'Nam', N'Kỹ thuật viên', '2019-01-20', 9600000),

('NV016', N'Ngô Thị Kiều My', N'Nữ', N'Nhân viên hỗ trợ bạn đọc', '2022-11-12', 7600000),
('NV017', N'Phạm Hoàng Long', N'Nam', N'Nhân viên kho', '2020-04-01', 8700000),
('NV018', N'Huỳnh Mỹ Linh', N'Nữ', N'Nhân viên thủ thư', '2021-12-06', 8000000),
('NV019', N'Tạ Đức Tín', N'Nam', N'Nhân viên ghi nhận vi phạm', '2019-07-27', 7400000),
('NV020', N'Vũ Thị Thanh', N'Nữ', N'Nhân viên quản lý tài liệu số', '2023-01-15', 8200000),

('NV021', N'Nguyễn Minh Hoàng', N'Nam', N'Quản lý thiết bị', '2018-05-09', 11000000),
('NV022', N'Lâm Thị Tuyết Mai', N'Nữ', N'Kế toán', '2019-08-19', 10200000),
('NV023', N'Trương Quốc Thịnh', N'Nam', N'Nhân viên hỗ trợ bạn đọc', '2021-05-11', 7600000),
('NV024', N'Đoàn Ngọc Hà', N'Nữ', N'Nhân viên thủ thư', '2020-10-29', 8500000),
('NV025', N'Hồ Nhật Trường', N'Nam', N'Nhân viên lưu trữ tài liệu', '2022-03-03', 7800000);
GO
-- Thêm hóa đơn để các nhân viên NV006..NV025 đều có hóa đơn phụ trách
INSERT INTO HOADON VALUES
('HD011', '2024-12-01', 'DG006', 'NV006', 145000),
('HD012', '2024-12-05', 'DG007', 'NV007', 210000),
('HD013', '2024-12-10', 'DG008', 'NV008', 175000),
('HD014', '2024-12-15', 'DG009', 'NV009',  98000),
('HD015', '2024-12-20', 'DG010', 'NV010', 132000),

('HD016', '2024-12-22', 'DG011', 'NV011', 265000),
('HD017', '2024-12-26', 'DG012', 'NV012', 198000),
('HD018', '2024-12-28', 'DG013', 'NV013', 305000),
('HD019', '2024-12-30', 'DG014', 'NV014', 156000),
('HD020', '2025-01-03', 'DG015', 'NV015', 222000),

('HD021', '2025-01-05', 'DG001', 'NV016',  99000),
('HD022', '2025-01-08', 'DG002', 'NV017', 187000),
('HD023', '2025-01-12', 'DG003', 'NV018', 143000),
('HD024', '2025-01-16', 'DG004', 'NV019', 204000),
('HD025', '2025-01-20', 'DG005', 'NV020', 276000),

('HD026', '2025-01-24', 'DG006', 'NV021', 163000),
('HD027', '2025-01-28', 'DG007', 'NV022', 189000),
('HD028', '2025-02-02', 'DG008', 'NV023', 158000),
('HD029', '2025-02-06', 'DG009', 'NV024', 241000),
('HD030', '2025-02-10', 'DG010', 'NV025', 193000);

-- 1. Lấy tất cả nhân viên
IF OBJECT_ID('dbo.sp_NhanVien_SelectAll', 'P') IS NOT NULL
    DROP PROC dbo.sp_NhanVien_SelectAll;
GO
CREATE PROC dbo.sp_NhanVien_SelectAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MANV, HOTEN, PHAI, CHUCVU, NGAYVAOLAM, LUONG
    FROM NHANVIEN
    ORDER BY MANV;
END;
GO
-- 2. Thêm nhân viên
IF OBJECT_ID('dbo.sp_NhanVien_Insert', 'P') IS NOT NULL
    DROP PROC dbo.sp_NhanVien_Insert;
GO
CREATE PROC dbo.sp_NhanVien_Insert
    @MANV       CHAR(10),
    @HOTEN      NVARCHAR(100),
    @PHAI       NVARCHAR(5),
    @CHUCVU     NVARCHAR(50),
    @NGAYVAOLAM DATE,
    @LUONG      DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO NHANVIEN(MANV, HOTEN, PHAI, CHUCVU, NGAYVAOLAM, LUONG)
    VALUES (@MANV, @HOTEN, @PHAI, @CHUCVU, @NGAYVAOLAM, @LUONG);
END;
GO
-- 3. Cập nhật nhân viên
IF OBJECT_ID('dbo.sp_NhanVien_Update', 'P') IS NOT NULL
    DROP PROC dbo.sp_NhanVien_Update;
GO
CREATE PROC dbo.sp_NhanVien_Update
    @MANV       CHAR(10),
    @HOTEN      NVARCHAR(100),
    @PHAI       NVARCHAR(5),
    @CHUCVU     NVARCHAR(50),
    @NGAYVAOLAM DATE,
    @LUONG      DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE NHANVIEN
    SET HOTEN      = @HOTEN,
        PHAI       = @PHAI,
        CHUCVU     = @CHUCVU,
        NGAYVAOLAM = @NGAYVAOLAM,
        LUONG      = @LUONG
    WHERE MANV = @MANV;
END;
GO
-- 4. Xóa nhân viên
IF OBJECT_ID('dbo.sp_NhanVien_Delete', 'P') IS NOT NULL
    DROP PROC dbo.sp_NhanVien_Delete;
GO
CREATE PROC dbo.sp_NhanVien_Delete
    @MANV CHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM NHANVIEN
    WHERE MANV = @MANV;
END;
GO


---------------------------------------------------------------
-- chuong 3 cua THANH TRUC-- QUẢN LÝ NGƯỜI DÙNG, PHÂN QUYỀN --
---------------------------------------------------------------
-- 1. Tạo login
CREATE LOGIN NVQuanLy WITH PASSWORD = '123456';
CREATE LOGIN NVBanHang WITH PASSWORD = '123456';
CREATE LOGIN KhachXem WITH PASSWORD = '123456';

-- 2. Tạo user trong database
USE QL_THUVIEN;
CREATE USER NVQuanLyUser FOR LOGIN NVQuanLy;
CREATE USER NVBanHangUser FOR LOGIN NVBanHang;
CREATE USER KhachXemUser FOR LOGIN KhachXem;
-- Gán quyền (không cần CREATE USER nữa)
EXEC sp_addrolemember 'db_datareader', 'KhachXemUser';
EXEC sp_addrolemember 'db_datawriter', 'NVBanHangUser';
EXEC sp_addrolemember 'db_owner', 'NVQuanLyUser';
GO
-- 3. Tạo role
CREATE ROLE role_QuanLy;
CREATE ROLE role_BanHang;
CREATE ROLE role_KhachXem;

-- 4. Cấp quyền cho từng role
GRANT SELECT, INSERT, UPDATE, DELETE ON SACH TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON HOADON TO role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON CHITIET_HOADON TO role_QuanLy;

GRANT SELECT, INSERT ON HOADON TO role_BanHang;
GRANT SELECT, INSERT ON CHITIET_HOADON TO role_BanHang;
GRANT SELECT ON SACH TO role_BanHang;

GRANT SELECT ON SACH TO role_KhachXem;

-- 5. Gán user vào role
EXEC sp_addrolemember 'role_QuanLy', 'NVQuanLyUser';
EXEC sp_addrolemember 'role_BanHang', 'NVBanHangUser';
EXEC sp_addrolemember 'role_KhachXem', 'KhachXemUser';

-- 6. Thu hồi thử quyền
REVOKE INSERT ON HOADON FROM role_BanHang;
DENY DELETE ON SACH TO role_QuanLy;
-- Kiểm tra SELECT
SELECT * FROM SACH;

-- Kiểm tra INSERT
INSERT INTO SACH VALUES ('S999', N'Sách test', 2024, 100000, 5, 'TL001', 'TG001', 'NXB01', 'K001');

-- Kiểm tra UPDATE
UPDATE SACH SET GIA = 200000 WHERE MASACH = 'S999';

-- Kiểm tra DELETE
DELETE FROM SACH WHERE MASACH = 'S999';

----------------------------------------
------------CHUONG 3 CUA KHA------------
----------------------------------------

--- Lập lịch sao lưu tự động (sử dụng SQL Agent).
--Script tạo Job trong SQL Server Agent
USE msdb;
GO

-- Tạo job
EXEC sp_add_job @job_name = N'Backup_QLTHUVIEN';

-- Bước backup
EXEC sp_add_jobstep
    @job_name = N'Backup_QLTHUVIEN',
    @step_name = N'Full backup QLTHUVIEN',
    @subsystem = N'TSQL',
    @command = N'BACKUP DATABASE QL_THUVIEN
                 TO DISK = N''D:\Backup\QLTHUVIEN_'' + CONVERT(VARCHAR(8), GETDATE(), 112) + ''.bak''
                 WITH INIT, FORMAT;',
    @database_name = N'master';

-- Lịch hàng ngày lúc 23:00
EXEC sp_add_schedule
    @schedule_name = N'Backup_QLTHUVIEN_Daily',
    @freq_type = 4, -- daily
    @freq_interval = 1,
    @active_start_time = 230000;

-- Gắn schedule và job server
EXEC sp_attach_schedule @job_name = N'Backup_QLTHUVIEN', @schedule_name = N'Backup_QLTHUVIEN_Daily';
EXEC sp_add_jobserver @job_name = N'Backup_QLTHUVIEN';
GO
--khôi phục (ghi vào báo cáo)
-- Restore database (ví dụ restore bản sao lưu 20241027)
RESTORE DATABASE QL_THUVIEN
FROM DISK = 'D:\Backup\QLTHUVIEN_20241027.bak'
WITH REPLACE, RECOVERY;

