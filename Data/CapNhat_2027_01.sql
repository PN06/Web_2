-- =====================================================
-- CẬP NHẬT DATABASE (bắt buộc chạy trước khi chạy web)
-- Chạy SAU file PTUDWEB_NhuPhamNguyenNgoc_66132585_DB.sql.
-- Chạy lại nhiều lần cũng không sao, không xóa dữ liệu cũ.
-- =====================================================
USE DbQLBHShopCL;
GO

IF COL_LENGTH('DonBH', 'PhiShip') IS NULL
    ALTER TABLE DonBH ADD PhiShip MONEY NOT NULL CONSTRAINT DF_DonBH_PhiShip DEFAULT 0;
IF COL_LENGTH('DonBH', 'TenNguoiNhan') IS NULL
    ALTER TABLE DonBH ADD TenNguoiNhan NVARCHAR(60) NULL;
IF COL_LENGTH('DonBH', 'DienThoaiNhan') IS NULL
    ALTER TABLE DonBH ADD DienThoaiNhan VARCHAR(15) NULL;
GO

-- Đổi mã đơn bán, khách hàng, xã/phường từ TINYINT (tối đa 255) sang INT
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'DonBH' AND COLUMN_NAME = 'MaDBH' AND DATA_TYPE = 'tinyint')
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRAN;

    ALTER TABLE CTBH DROP CONSTRAINT FK_CTBH_DonBH;
    ALTER TABLE CTBH DROP CONSTRAINT PK_CTBH;
    ALTER TABLE DonBH DROP CONSTRAINT FK_DonBH_XaPhuong;
    ALTER TABLE DonBH DROP CONSTRAINT FK_DonBH_KhachHang;
    ALTER TABLE DonBH DROP CONSTRAINT PK_DonBH;
    ALTER TABLE KhachHang DROP CONSTRAINT FK_KhachHang_XaPhuong;
    ALTER TABLE KhachHang DROP CONSTRAINT PK_KhachHang;
    ALTER TABLE NhaCC DROP CONSTRAINT FK_NhaCC_XaPhuong;
    ALTER TABLE XaPhuong DROP CONSTRAINT PK_XaPhuong;

    ALTER TABLE XaPhuong ALTER COLUMN MaXP INT NOT NULL;
    ALTER TABLE NhaCC ALTER COLUMN MaXP INT NOT NULL;
    ALTER TABLE KhachHang ALTER COLUMN MaKH INT NOT NULL;
    ALTER TABLE KhachHang ALTER COLUMN MaXP INT NOT NULL;
    ALTER TABLE DonBH ALTER COLUMN MaDBH INT NOT NULL;
    ALTER TABLE DonBH ALTER COLUMN MaXP INT NOT NULL;
    ALTER TABLE DonBH ALTER COLUMN MaKH INT NOT NULL;
    ALTER TABLE CTBH ALTER COLUMN MaDBH INT NOT NULL;

    ALTER TABLE XaPhuong ADD CONSTRAINT PK_XaPhuong PRIMARY KEY (MaXP);
    ALTER TABLE NhaCC ADD CONSTRAINT FK_NhaCC_XaPhuong FOREIGN KEY (MaXP) REFERENCES XaPhuong(MaXP);
    ALTER TABLE KhachHang ADD CONSTRAINT PK_KhachHang PRIMARY KEY (MaKH);
    ALTER TABLE KhachHang ADD CONSTRAINT FK_KhachHang_XaPhuong FOREIGN KEY (MaXP) REFERENCES XaPhuong(MaXP);
    ALTER TABLE DonBH ADD CONSTRAINT PK_DonBH PRIMARY KEY (MaDBH);
    ALTER TABLE DonBH ADD CONSTRAINT FK_DonBH_XaPhuong FOREIGN KEY (MaXP) REFERENCES XaPhuong(MaXP);
    ALTER TABLE DonBH ADD CONSTRAINT FK_DonBH_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH);
    ALTER TABLE CTBH ADD CONSTRAINT PK_CTBH PRIMARY KEY (MaDBH, MaSP);
    ALTER TABLE CTBH ADD CONSTRAINT FK_CTBH_DonBH FOREIGN KEY (MaDBH) REFERENCES DonBH(MaDBH);

    COMMIT;
END;
GO

-- Lưu phí ship và người nhận của từng đơn
CREATE OR ALTER PROC DonBH_Them
    @NgayDat DATETIME,
    @NgayGiao DATETIME,
    @DCGH NVARCHAR(150),
    @MaXP INT,
    @MaNV TINYINT,
    @MaKH INT,
    @PhiShip MONEY = 0,
    @TenNguoiNhan NVARCHAR(60) = NULL,
    @DienThoaiNhan VARCHAR(15) = NULL
AS
BEGIN
    SET XACT_ABORT ON;
    DECLARE @MaDBH INT;
    BEGIN TRAN;
    SELECT @MaDBH = ISNULL(MAX(MaDBH), 0) + 1 FROM DonBH WITH (UPDLOCK, HOLDLOCK);

    INSERT INTO DonBH (MaDBH, NgayDat, NgayGiao, DCGH, MaXP, MaNV, MaKH, TrangThai, LyDoHuy, PhiShip, TenNguoiNhan, DienThoaiNhan)
    VALUES (@MaDBH, ISNULL(@NgayDat, GETDATE()), @NgayGiao, @DCGH, @MaXP, @MaNV, @MaKH, N'Chờ xác nhận', NULL, @PhiShip, @TenNguoiNhan, @DienThoaiNhan);
    COMMIT;

    SELECT @MaDBH AS MaDBHMoi;
END;
GO

-- Lưu trạng thái ẩn/hiện và trả về mã sản phẩm vừa cấp
CREATE OR ALTER PROC SanPham_Them
    @TenSP NVARCHAR(40),
    @DonGia MONEY,
    @AnhDD NVARCHAR(100),
    @MoTaTT NVARCHAR(100),
    @ThongTinCT NTEXT,
    @MaNSP TINYINT,
    @MaLSP TINYINT,
    @MaDV TINYINT,
    @TrangThai BIT = 1
AS
BEGIN
    DECLARE @MaSP TINYINT = 1;

    WHILE EXISTS (SELECT 1 FROM SanPham WHERE MaSP = @MaSP)
    BEGIN
        IF @MaSP = 255
        BEGIN
            RAISERROR (N'Đã hết mã sản phẩm!', 16, 1);
            RETURN;
        END;
        SET @MaSP = @MaSP + 1;
    END;

    INSERT INTO SanPham
        (MaSP, TenSP, DonGia, AnhDD, MoTaTT, ThongTinCT, MaNSP, MaLSP, MaDV, TrangThai)
    VALUES
        (@MaSP, @TenSP, @DonGia, @AnhDD, @MoTaTT, @ThongTinCT, @MaNSP, @MaLSP, @MaDV, @TrangThai);

    SELECT @MaSP AS MaSPMoi;
END;
GO

CREATE OR ALTER PROC SanPham_Sua
    @MaSP TINYINT,
    @TenSP NVARCHAR(40),
    @DonGia MONEY,
    @AnhDD NVARCHAR(100),
    @MoTaTT NVARCHAR(100),
    @ThongTinCT NTEXT,
    @MaNSP TINYINT,
    @MaLSP TINYINT,
    @MaDV TINYINT,
    @TrangThai BIT = NULL
AS
BEGIN
    UPDATE SanPham
    SET TenSP = @TenSP,
        DonGia = @DonGia,
        AnhDD = @AnhDD,
        MoTaTT = @MoTaTT,
        ThongTinCT = @ThongTinCT,
        MaNSP = @MaNSP,
        MaLSP = @MaLSP,
        MaDV = @MaDV,
        TrangThai = ISNULL(@TrangThai, TrangThai)
    WHERE MaSP = @MaSP;
END;
GO

-- Các thủ tục dùng mã kiểu INT
CREATE OR ALTER PROC XaPhuong_CT
    @MaXP INT
AS
BEGIN
    SELECT MaXP, TenXP, MaTinh FROM XaPhuong WHERE MaXP = @MaXP;
END;
GO

CREATE OR ALTER PROC XaPhuong_Them
    @TenXP NVARCHAR(50),
    @MaTinh TINYINT
AS
BEGIN
    SET XACT_ABORT ON;
    DECLARE @MaXP INT;
    BEGIN TRAN;
    SELECT @MaXP = ISNULL(MAX(MaXP), 0) + 1 FROM XaPhuong WITH (UPDLOCK, HOLDLOCK);

    INSERT INTO XaPhuong (MaXP, TenXP, MaTinh)
    VALUES (@MaXP, @TenXP, @MaTinh);
    COMMIT;
END;
GO

CREATE OR ALTER PROC XaPhuong_Sua
    @MaXP INT,
    @TenXP NVARCHAR(50),
    @MaTinh TINYINT
AS
BEGIN
    UPDATE XaPhuong
    SET TenXP = @TenXP, MaTinh = @MaTinh
    WHERE MaXP = @MaXP;
END;
GO

CREATE OR ALTER PROC XaPhuong_Xoa
    @MaXP INT
AS
BEGIN
    DELETE FROM XaPhuong WHERE MaXP = @MaXP;
END;
GO

CREATE OR ALTER PROC NhaCC_Them
    @TenNCC NVARCHAR(100),
    @DienThoai VARCHAR(15),
    @Email VARCHAR(100),
    @DiaChi NVARCHAR(150),
    @MaXP INT
AS
BEGIN
    DECLARE @MaNCC TINYINT = 1;
    WHILE EXISTS (SELECT 1 FROM NhaCC WHERE MaNCC = @MaNCC)
    BEGIN
        IF @MaNCC = 255
        BEGIN
            RAISERROR (N'Đã hết mã nhà cung cấp!', 16, 1);
            RETURN;
        END;
        SET @MaNCC = @MaNCC + 1;
    END;

    INSERT INTO NhaCC (MaNCC, TenNCC, DienThoai, Email, DiaChi, MaXP)
    VALUES (@MaNCC, @TenNCC, @DienThoai, @Email, @DiaChi, @MaXP);
END;
GO

CREATE OR ALTER PROC NhaCC_Sua
    @MaNCC TINYINT,
    @TenNCC NVARCHAR(100),
    @DienThoai VARCHAR(15),
    @Email VARCHAR(100),
    @DiaChi NVARCHAR(150),
    @MaXP INT
AS
BEGIN
    UPDATE NhaCC
    SET TenNCC = @TenNCC,
        DienThoai = @DienThoai,
        Email = @Email,
        DiaChi = @DiaChi,
        MaXP = @MaXP
    WHERE MaNCC = @MaNCC;
END;
GO

CREATE OR ALTER PROC KhachHang_CT
    @MaKH INT
AS
BEGIN
    SELECT * FROM KhachHang WHERE MaKH = @MaKH;
END;
GO

CREATE OR ALTER PROC KhachHang_Them
    @HoKH NVARCHAR(30),
    @TenKH NVARCHAR(20),
    @DienThoai VARCHAR(15),
    @Email VARCHAR(100),
    @DiaChi NVARCHAR(150),
    @MaXP INT,
    @TenDN VARCHAR(50),
    @MatKhau VARCHAR(100)
AS
BEGIN
    SET XACT_ABORT ON;
    DECLARE @MaKH INT;
    BEGIN TRAN;
    SELECT @MaKH = ISNULL(MAX(MaKH), 0) + 1 FROM KhachHang WITH (UPDLOCK, HOLDLOCK);

    INSERT INTO KhachHang (MaKH, HoKH, TenKH, DienThoai, Email, DiaChi, MaXP, TenDN, MatKhau)
    VALUES (@MaKH, @HoKH, @TenKH, @DienThoai, @Email, @DiaChi, @MaXP, @TenDN, @MatKhau);
    COMMIT;
END;
GO

CREATE OR ALTER PROC KhachHang_Sua
    @MaKH INT,
    @HoKH NVARCHAR(30),
    @TenKH NVARCHAR(20),
    @DienThoai VARCHAR(15),
    @Email VARCHAR(100),
    @DiaChi NVARCHAR(150),
    @MaXP INT,
    @TenDN VARCHAR(50),
    @MatKhau VARCHAR(100)
AS
BEGIN
    UPDATE KhachHang
    SET HoKH = @HoKH,
        TenKH = @TenKH,
        DienThoai = @DienThoai,
        Email = @Email,
        DiaChi = @DiaChi,
        MaXP = @MaXP,
        TenDN = @TenDN,
        MatKhau = @MatKhau
    WHERE MaKH = @MaKH;
END;
GO

CREATE OR ALTER PROC KhachHang_Xoa
    @MaKH INT
AS
BEGIN
    DELETE FROM KhachHang WHERE MaKH = @MaKH;
END;
GO

CREATE OR ALTER PROC DonBH_CT
    @MaDBH INT
AS
BEGIN
    SELECT * FROM DonBH WHERE MaDBH = @MaDBH;
END;
GO

CREATE OR ALTER PROC DonBH_Sua
    @MaDBH INT,
    @NgayDat DATETIME,
    @NgayGiao DATETIME,
    @DCGH NVARCHAR(150),
    @MaXP INT,
    @MaNV TINYINT,
    @MaKH INT,
    @TrangThai NVARCHAR(50) = N'Chờ xác nhận',
    @LyDoHuy NVARCHAR(250) = NULL
AS
BEGIN
    UPDATE DonBH
    SET NgayDat = @NgayDat,
        NgayGiao = @NgayGiao,
        DCGH = @DCGH,
        MaXP = @MaXP,
        MaNV = @MaNV,
        MaKH = @MaKH,
        TrangThai = ISNULL(@TrangThai, TrangThai),
        LyDoHuy = @LyDoHuy
    WHERE MaDBH = @MaDBH;
END;
GO

CREATE OR ALTER PROC DonBH_CapNhatTrangThai
    @MaDBH INT,
    @TrangThai NVARCHAR(50)
AS
BEGIN
    UPDATE DonBH
    SET TrangThai = @TrangThai,
        NgayGiao = CASE WHEN @TrangThai = N'Đã giao thành công' THEN GETDATE() ELSE NgayGiao END
    WHERE MaDBH = @MaDBH;
END;
GO

CREATE OR ALTER PROC DonBH_HuyDon
    @MaDBH INT,
    @LyDoHuy NVARCHAR(250)
AS
BEGIN
    UPDATE DonBH
    SET TrangThai = N'Đã hủy',
        LyDoHuy = @LyDoHuy
    WHERE MaDBH = @MaDBH
      AND TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận');
END;
GO

CREATE OR ALTER PROC DonBH_Xoa
    @MaDBH INT
AS
BEGIN
    DELETE FROM CTBH WHERE MaDBH = @MaDBH;
    DELETE FROM DonBH WHERE MaDBH = @MaDBH;
END;
GO

CREATE OR ALTER PROC CTBH_DS
    @MaDBH INT
AS
BEGIN
    SELECT ct.MaDBH, ct.MaSP, sp.TenSP, ct.SLB, ct.DGB
    FROM CTBH ct
    INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
    WHERE ct.MaDBH = @MaDBH;
END;
GO

CREATE OR ALTER PROC CTBH_Them
    @MaDBH INT,
    @MaSP TINYINT,
    @SLB INT,
    @DGB MONEY
AS
BEGIN
    IF EXISTS (SELECT 1 FROM CTBH WHERE MaDBH = @MaDBH AND MaSP = @MaSP)
        UPDATE CTBH SET SLB = SLB + @SLB, DGB = @DGB WHERE MaDBH = @MaDBH AND MaSP = @MaSP;
    ELSE
        INSERT INTO CTBH (MaDBH, MaSP, SLB, DGB) VALUES (@MaDBH, @MaSP, @SLB, @DGB);
END;
GO

CREATE OR ALTER PROC CTBH_Sua
    @MaDBH INT,
    @MaSP TINYINT,
    @SLB INT,
    @DGB MONEY
AS
BEGIN
    UPDATE CTBH
    SET SLB = @SLB, DGB = @DGB
    WHERE MaDBH = @MaDBH AND MaSP = @MaSP;
END;
GO

CREATE OR ALTER PROC CTBH_Xoa
    @MaDBH INT,
    @MaSP TINYINT
AS
BEGIN
    DELETE FROM CTBH WHERE MaDBH = @MaDBH AND MaSP = @MaSP;
END;
GO

-- Sửa phân loại sai trong dữ liệu mẫu (chỉ đổi những dòng vẫn còn ở loại cũ)
IF NOT EXISTS (SELECT 1 FROM LoaiSP WHERE TenLSP = N'Vợt Lining')
    EXEC LoaiSP_Them @TenLSP = N'Vợt Lining', @MaNSP = 1;
IF NOT EXISTS (SELECT 1 FROM LoaiSP WHERE TenLSP = N'Quấn Cán Vợt')
    EXEC LoaiSP_Them @TenLSP = N'Quấn Cán Vợt', @MaNSP = 4;
IF NOT EXISTS (SELECT 1 FROM LoaiSP WHERE TenLSP = N'Quần & Váy')
    EXEC LoaiSP_Them @TenLSP = N'Quần & Váy', @MaNSP = 3;

UPDATE sp SET MaLSP = (SELECT MIN(MaLSP) FROM LoaiSP WHERE TenLSP = N'Vợt Lining')
FROM SanPham sp JOIN LoaiSP l ON l.MaLSP = sp.MaLSP
WHERE l.TenLSP = N'Vợt Yonex' AND sp.TenSP LIKE N'Vợt%Lining%';

UPDATE sp SET MaLSP = (SELECT MIN(MaLSP) FROM LoaiSP WHERE TenLSP = N'Quấn Cán Vợt')
FROM SanPham sp JOIN LoaiSP l ON l.MaLSP = sp.MaLSP
WHERE l.TenLSP = N'Cước Căng Vợt' AND sp.TenSP LIKE N'Quấn Cán%';

UPDATE sp SET MaLSP = (SELECT MIN(MaLSP) FROM LoaiSP WHERE TenLSP = N'Quần & Váy')
FROM SanPham sp JOIN LoaiSP l ON l.MaLSP = sp.MaLSP
WHERE l.TenLSP = N'Áo Đấu' AND (sp.TenSP LIKE N'Quần%' OR sp.TenSP LIKE N'Váy%');
GO
