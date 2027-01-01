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

-- Lưu phí ship và người nhận của từng đơn
CREATE OR ALTER PROC DonBH_Them
    @NgayDat DATETIME,
    @NgayGiao DATETIME,
    @DCGH NVARCHAR(150),
    @MaXP TINYINT,
    @MaNV TINYINT,
    @MaKH TINYINT,
    @PhiShip MONEY = 0,
    @TenNguoiNhan NVARCHAR(60) = NULL,
    @DienThoaiNhan VARCHAR(15) = NULL
AS
BEGIN
    DECLARE @MaDBH TINYINT = 1;
    WHILE EXISTS (SELECT 1 FROM DonBH WHERE MaDBH = @MaDBH)
    BEGIN
        IF @MaDBH = 255
        BEGIN
            RAISERROR (N'Đã hết mã đơn bán hàng!', 16, 1);
            RETURN;
        END;
        SET @MaDBH = @MaDBH + 1;
    END;

    INSERT INTO DonBH (MaDBH, NgayDat, NgayGiao, DCGH, MaXP, MaNV, MaKH, TrangThai, LyDoHuy, PhiShip, TenNguoiNhan, DienThoaiNhan)
    VALUES (@MaDBH, ISNULL(@NgayDat, GETDATE()), @NgayGiao, @DCGH, @MaXP, @MaNV, @MaKH, N'Chờ xác nhận', NULL, @PhiShip, @TenNguoiNhan, @DienThoaiNhan);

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
