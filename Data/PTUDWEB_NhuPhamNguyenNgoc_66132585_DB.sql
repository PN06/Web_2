USE master;
GO

/*-- 1. Xóa database cũ nếu tồn tại và tạo lại đúng tên
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'DbQLBHCauLong')
BEGIN
    ALTER DATABASE DbQLBHCauLong SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE DbQLBHCauLong;
END
GO*/

-- =====================================================
-- 1. TẠO DATABASE
-- =====================================================

CREATE DATABASE DbQLBHShopCL;
GO

USE DbQLBHShopCL;
GO


-- =====================================================
-- 2. TẠO CÁC BẢNG
-- =====================================================

-- BẢNG 01: DonViTinh
CREATE TABLE DonViTinh (
    MaDV TINYINT NOT NULL,
    TenDVT NVARCHAR(20) NOT NULL,
    CONSTRAINT PK_DonViTinh PRIMARY KEY (MaDV)
);
GO

-- BẢNG 02: NhomSP
CREATE TABLE NhomSP (
    MaNSP TINYINT NOT NULL,
    TenNSP NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_NhomSP PRIMARY KEY (MaNSP)
);
GO

-- BẢNG 03: LoaiSP
CREATE TABLE LoaiSP (
    MaLSP TINYINT NOT NULL,
    TenLSP NVARCHAR(100) NOT NULL,
    MaNSP TINYINT NOT NULL,
    CONSTRAINT PK_LoaiSP PRIMARY KEY (MaLSP),
    CONSTRAINT FK_LoaiSP_NhomSP FOREIGN KEY (MaNSP) REFERENCES NhomSP(MaNSP)
);
GO

-- BẢNG 04: SanPham
CREATE TABLE SanPham (
    MaSP TINYINT NOT NULL,
    TenSP NVARCHAR(40) NOT NULL,
    DonGia MONEY NOT NULL DEFAULT 0,
    AnhDD NVARCHAR(100) NULL,
    MoTaTT NVARCHAR(100) NULL,
    ThongTinCT NTEXT NULL,
    MaDV TINYINT NOT NULL,
    MaNSP TINYINT NOT NULL,
    MaLSP TINYINT NOT NULL,
    CONSTRAINT PK_SanPham PRIMARY KEY (MaSP),
    CONSTRAINT FK_SanPham_DonViTinh FOREIGN KEY (MaDV) REFERENCES DonViTinh(MaDV),
    CONSTRAINT FK_SanPham_NhomSP FOREIGN KEY (MaNSP) REFERENCES NhomSP(MaNSP),
    CONSTRAINT FK_SanPham_LoaiSP FOREIGN KEY (MaLSP) REFERENCES LoaiSP(MaLSP)
);
GO

-- BẢNG 05: Tinh
CREATE TABLE Tinh (
    MaTinh TINYINT NOT NULL,
    TenTinh NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_Tinh PRIMARY KEY (MaTinh)
);
GO

-- BẢNG 06: XaPhuong
CREATE TABLE XaPhuong (
    MaXP TINYINT NOT NULL,
    TenXP NVARCHAR(50) NOT NULL,
    MaTinh TINYINT NOT NULL,
    CONSTRAINT PK_XaPhuong PRIMARY KEY (MaXP),
    CONSTRAINT FK_XaPhuong_Tinh FOREIGN KEY (MaTinh) REFERENCES Tinh(MaTinh)
);
GO

-- BẢNG 07: PhongBan
CREATE TABLE PhongBan (
    MaPB TINYINT NOT NULL,
    TenPB NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_PhongBan PRIMARY KEY (MaPB)
);
GO

-- BẢNG 08: NhanVien
CREATE TABLE NhanVien (
    MaNV TINYINT NOT NULL,
    HoNV NVARCHAR(30) NOT NULL,
    TenNV NVARCHAR(20) NOT NULL,
    DienThoai VARCHAR(15) NULL,
    Email VARCHAR(100) NULL,
    TenDN VARCHAR(50) NOT NULL,
    MatKhau VARCHAR(100) NOT NULL,
    AnhNV NVARCHAR(100) NULL,
    MaPB TINYINT NOT NULL,
    CONSTRAINT PK_NhanVien PRIMARY KEY (MaNV),
    CONSTRAINT FK_NhanVien_PhongBan FOREIGN KEY (MaPB) REFERENCES PhongBan(MaPB)
);
GO

-- BẢNG 09: Quyen
CREATE TABLE Quyen (
    MaQuyen TINYINT NOT NULL,
    TenQuyen NVARCHAR(50) NOT NULL,
    MoTa NVARCHAR(200) NULL,
    CONSTRAINT PK_Quyen PRIMARY KEY (MaQuyen)
);
GO

-- BẢNG 10: PhanQuyen
CREATE TABLE PhanQuyen (
    MaQuyen TINYINT NOT NULL,
    MaNV TINYINT NOT NULL,
    CONSTRAINT PK_PhanQuyen PRIMARY KEY (MaQuyen, MaNV),
    CONSTRAINT FK_PhanQuyen_Quyen FOREIGN KEY (MaQuyen) REFERENCES Quyen(MaQuyen),
    CONSTRAINT FK_PhanQuyen_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO

-- Ràng buộc duy nhất 1 Admin (MaQuyen = 1)
CREATE UNIQUE INDEX UX_PhanQuyen_OnlyOneAdmin ON PhanQuyen(MaQuyen) WHERE MaQuyen = 1;
GO

-- BẢNG 11: NhaCC
CREATE TABLE NhaCC (
    MaNCC TINYINT NOT NULL,
    TenNCC NVARCHAR(100) NOT NULL,
    DienThoai VARCHAR(15) NULL,
    Email VARCHAR(100) NULL,
    DiaChi NVARCHAR(150) NULL,
    MaXP TINYINT NOT NULL,
    CONSTRAINT PK_NhaCC PRIMARY KEY (MaNCC),
    CONSTRAINT FK_NhaCC_XaPhuong FOREIGN KEY (MaXP) REFERENCES XaPhuong(MaXP)
);
GO

-- BẢNG 12: DonMH
CREATE TABLE DonMH (
    MaDMH TINYINT NOT NULL,
    NgayDat DATETIME NOT NULL DEFAULT GETDATE(),
    NgayGiao DATETIME NULL,
    MaNV TINYINT NOT NULL,
    MaNCC TINYINT NOT NULL,
    CONSTRAINT PK_DonMH PRIMARY KEY (MaDMH),
    CONSTRAINT FK_DonMH_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    CONSTRAINT FK_DonMH_NhaCC FOREIGN KEY (MaNCC) REFERENCES NhaCC(MaNCC)
);
GO

-- BẢNG 13: CTMH
CREATE TABLE CTMH (
    MaDMH TINYINT NOT NULL,
    MaSP TINYINT NOT NULL,
    SLM INT NOT NULL DEFAULT 1,
    DGM MONEY NOT NULL DEFAULT 0,
    CONSTRAINT PK_CTMH PRIMARY KEY (MaDMH, MaSP),
    CONSTRAINT FK_CTMH_DonMH FOREIGN KEY (MaDMH) REFERENCES DonMH(MaDMH),
    CONSTRAINT FK_CTMH_SanPham FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO

-- BẢNG 14: KhachHang
CREATE TABLE KhachHang (
    MaKH TINYINT NOT NULL,
    HoKH NVARCHAR(30) NOT NULL,
    TenKH NVARCHAR(20) NOT NULL,
    DienThoai VARCHAR(15) NULL,
    Email VARCHAR(100) NULL,
    DiaChi NVARCHAR(150) NULL,
    MaXP TINYINT NOT NULL,
    TenDN VARCHAR(50) NOT NULL,
    MatKhau VARCHAR(100) NOT NULL,
    CONSTRAINT PK_KhachHang PRIMARY KEY (MaKH),
    CONSTRAINT FK_KhachHang_XaPhuong FOREIGN KEY (MaXP) REFERENCES XaPhuong(MaXP)
);
GO

-- BẢNG 15: DonBH
CREATE TABLE DonBH (
    MaDBH TINYINT NOT NULL,
    NgayDat DATETIME NOT NULL DEFAULT GETDATE(),
    NgayGiao DATETIME NULL,
    DCGH NVARCHAR(150) NULL,
    MaXP TINYINT NOT NULL,
    MaNV TINYINT NOT NULL,
    MaKH TINYINT NOT NULL,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Chờ xác nhận',
    LyDoHuy NVARCHAR(250) NULL,
    CONSTRAINT PK_DonBH PRIMARY KEY (MaDBH),
    CONSTRAINT FK_DonBH_XaPhuong FOREIGN KEY (MaXP) REFERENCES XaPhuong(MaXP),
    CONSTRAINT FK_DonBH_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    CONSTRAINT FK_DonBH_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);
GO

-- BẢNG 16: CTBH
CREATE TABLE CTBH (
    MaDBH TINYINT NOT NULL,
    MaSP TINYINT NOT NULL,
    SLB INT NOT NULL DEFAULT 1,
    DGB MONEY NOT NULL DEFAULT 0,
    CONSTRAINT PK_CTBH PRIMARY KEY (MaDBH, MaSP),
    CONSTRAINT FK_CTBH_DonBH FOREIGN KEY (MaDBH) REFERENCES DonBH(MaDBH),
    CONSTRAINT FK_CTBH_SanPham FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO


-- =====================================================
-- 3. KIỂM TRA CÁC BẢNG
-- =====================================================

SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME;
GO


-- =====================================================
-- 4. THÊM DỮ LIỆU MẪU
-- =====================================================

-- BẢNG 02: NhomSP
INSERT INTO NhomSP (MaNSP, TenNSP) VALUES
(1, N'Vợt Cầu Lông'),
(2, N'Giày Cầu Lông'),
(3, N'Trang Phục'),
(4, N'Phụ Kiện & Cầu');
GO

-- BẢNG 03: LoaiSP
INSERT INTO LoaiSP (MaLSP, TenLSP, MaNSP) VALUES
(1, N'Vợt Yonex', 1),
(2, N'Vợt Victor', 1),
(3, N'Giày', 2),
(4, N'Áo Đấu', 3),
(5, N'Quả Cầu Lông', 4),
(6, N'Cước Căng Vợt', 4);
GO

-- BẢNG 01: DonViTinh
INSERT INTO DonViTinh (MaDV, TenDVT) VALUES
(1, N'Cây'),
(2, N'Đôi'),
(3, N'Bộ'),
(4, N'Ống'),
(5, N'Sợi'),
(6, N'Cái');
GO

-- BẢNG 04: SanPham
-- =====================================================
-- BẢNG 04: SanPham (15 SẢN PHẨM)
-- =====================================================

--  Nạp lại 32 sản phẩm chuẩn (đã bỏ Mizuno, đủ mã 6, 8, 9, 11, 15, 21)
INSERT INTO SanPham (MaSP, TenSP, DonGia, AnhDD, MoTaTT, ThongTinCT, MaNSP, MaLSP, MaDV) VALUES
-- 1. VỢT CẦU LÔNG (MaNSP = 1)
(1, N'Vợt Cầu Lông Yonex Astrox 100ZZ', 4690000, 'astrox_100zz.jpg', N'Bản 4U5, Kurenai, chuyên công', N'Thân vợt siêu cứng, lõi Namd, điểm ngọt tập trung cho cú smash uy lực', 1, 1, 1),
(2, N'Vợt Cầu Lông Yonex Arcsaber 11 Pro', 4250000, 'arcsaber_11pro.jpg', N'Bản 4U5, công thủ toàn diện', N'Kiểm soát cầu cực tốt, khung chắc chắn, phù hợp đánh đôi và đơn', 1, 1, 1),
(3, N'Vợt Cầu Lông Yonex Nanoflare 700 Pro', 3690000, 'nanoflare_700pro.jpg', N'Bản 4U5, thiên tốc độ', N'Nhẹ đầu, khung khí động học hỗ trợ phản tạt và thủ cầu nhanh', 1, 1, 1),
(4, N'Vợt Cầu Lông Lining Axforce 90', 4850000, 'lining_axforce_90.jpg', N'Bản 4U5, chuyên công', N'Thiết kế thân vợt cứng, hỗ trợ smash mạnh và cắm sân', 1, 1, 1),
(5, N'Vợt Cầu Lông Lining Calibar 900B', 3850000, 'lining_calibar_900b.jpg', N'Bản 3U/4U, công thủ linh hoạt', N'Khung vát 3D giảm cản gió, thân vợt cứng trung bình, trợ lực tốt', 1, 1, 1),
(6, N'Vợt Cầu Lông Lining Tectonic 7', 3150000, 'lining_tectonic_7.jpg', N'Bản 4U, thiên tốc độ & phản tạt', N'Carbon T1100G siêu bền, hồi phục mặt vợt nhanh sau mỗi pha đánh', 1, 1, 1),
(7, N'Vợt Cầu Lông Victor Thruster Ryuga II', 3990000, 'victor_ryuga_2.jpg', N'Bản 4U5, chuyên công', N'Công nghệ Wes 2.0, cán cầm Free Core chống rung hiệu quả', 1, 2, 1),
(8, N'Vợt Cầu Lông Victor Auraspeed 90K', 3900000, 'victor_auraspeed_90k.jpg', N'Bản 4U5, công thủ linh hoạt', N'Khung vợt khí động học, tăng tốc độ vung vợt', 1, 2, 1),
(9, N'Vợt Cầu Lông Victor DriveX 10 Metallic', 3750000, 'victor_drivex_10.jpg', N'Bản 4U5, điều cầu toàn diện', N'Trục carbon kết hợp sợi kim loại giúp ổn định và chuẩn xác khi đánh', 1, 2, 1),

-- 2. GIÀY CẦU LÔNG (MaNSP = 2)
(10, N'Giày Cầu Lông Yonex Power Cushion 65Z3', 3200000, 'yonex_65z3.jpg', N'Màu Trắng Đỏ', N'Đệm Power Cushion+ cao cấp giảm chấn thương, bám sân rất tốt', 2, 3, 2),
(11, N'Giày Cầu Lông Yonex Aerus Z2', 3100000, 'yonex_aerus_z2.jpg', N'Siêu nhẹ 240g', N'Dòng giày nhẹ nhất của Yonex, hỗ trợ di chuyển thanh thoát và bật nhảy êm', 2, 3, 2),
(12, N'Giày Cầu Lông Yonex Eclipsion Z3', 2890000, 'yonex_eclipsion_z3.jpg', N'Đen Vàng', N'Tăng cường độ ổn định khi di chuyển ngang và đổi hướng đột ngột', 2, 3, 2),
(13, N'Giày Cầu Lông Lining Ranger Lite', 1450000, 'lining_ranger_lite.jpg', N'Xanh Trắng', N'Thiết kế nhẹ, thoáng khí, phù hợp tập luyện hàng ngày', 2, 3, 2),
(14, N'Giày Cầu Lông Lining Saga Lite 6', 1650000, 'lining_saga_lite_6.jpg', N'Trắng Xanh', N'Đế BOUNSE+ đàn hồi cao, mũi giày bảo vệ ngón chân khi chạy lưới', 2, 3, 2),
(15, N'Giày Cầu Lông Lining Blade Pro', 2250000, 'lining_blade_pro.jpg', N'Trắng Đỏ', N'Tích hợp thanh carbon chống lật cổ chân, độ bám sân rất cao', 2, 3, 2),
(16, N'Giày Cầu Lông Victor A970', 1850000, 'victor_a970.jpg', N'Trắng Đen', N'Đế cao su chống trượt, hỗ trợ di chuyển linh hoạt trên sân thảm', 2, 3, 2),
(17, N'Giày Cầu Lông Victor P9200TTY', 2450000, 'victor_p9200tty.jpg', N'Trắng Hồng', N'Phiên bản Tai Tzu Ying, đế giữa dày chống sốc tốt khi tiếp đất', 2, 3, 2),
(18, N'Giày Cầu Lông Victor S82III', 2190000, 'victor_s82iii.jpg', N'Xanh Đen', N'Thiết kế form ôm chân, chất liệu lưới thoáng khí chống bí mùi', 2, 3, 2),

-- 3. TRANG PHỤC CẦU LÔNG (MaNSP = 3)
(19, N'Áo Cầu Lông Yonex Nam', 450000, 'ao_yonex_nam.jpg', N'Màu Đen, Size L', N'Chất liệu vải thể thao thấm hút mồ hôi tốt, nhẹ và thoáng mát', 3, 4, 3),
(20, N'Áo Cầu Lông Lining Nam ATST165', 520000, 'ao_lining_atst165.jpg', N'Màu Xanh Navy, Size L', N'Công nghệ AT DRY làm mát nhanh, thấm hút mồ hôi tối ưu', 3, 4, 3),
(21, N'Áo Cầu Lông Victor Nữ T-30005', 480000, 'ao_victor_nu_t30005.jpg', N'Màu Trắng Hồng, Size M', N'Form dáng thể thao năng động, chất vải co giãn 4 chiều thoáng mát', 3, 4, 3),
(22, N'Quần Cầu Lông Victor Nam', 350000, 'quan_victor_nam.jpg', N'Màu Đen, Size L', N'Vải co giãn, thoáng mát, tạo cảm giác thoải mái khi di chuyển', 3, 4, 3),
(23, N'Quần Cầu Lông Yonex 15115EX', 390000, 'quan_yonex_15115.jpg', N'Màu Trắng, Size L', N'Chất liệu polyester nhẹ, chống nhăn, lưng thun co giãn êm ái', 3, 4, 3),
(24, N'Quần Cầu Lông Lining Nam AKST', 360000, 'quan_lining_akst.jpg', N'Màu Xám Đen, Size XL', N'Thiết kế thoáng khí, đường may chắc chắn phù hợp vận động cường độ cao', 3, 4, 3),
(25, N'Váy Cầu Lông Yonex Nữ 26085', 590000, 'vay_yonex_26085.jpg', N'Màu Trắng, Size M', N'Kèm quần bảo hộ bên trong, xếp ly nhẹ tạo sự thoải mái khi di chuyển', 3, 4, 3),
(26, N'Váy Cầu Lông Victor Nữ R-3020', 520000, 'vay_victor_r3020.jpg', N'Màu Đen, Size M', N'Chất vải co giãn mát lạnh, thấm hút mồ hôi tốt khi thi đấu', 3, 4, 3),

-- 4. PHỤ KIỆN & CẦU (MaNSP = 4)
(27, N'Cước Căng Vợt Yonex BG66 Ultimax', 210000, 'cuoc_bg66_ultimax.jpg', N'Đường kính 0.65mm, Trắng', N'Tiếng nổ cực to, độ nẩy xuất sắc, trợ lực tốt cho người chơi phong trào', 4, 6, 5),
(28, N'Cước Căng Vợt Yonex Exbolt 63', 230000, 'cuoc_exbolt_63.jpg', N'Đường kính 0.63mm, Đen', N'Sợi Forged Fiber siêu bền so với dòng cước mảnh, kiểm soát cầu tốt', 4, 6, 5),
(29, N'Quấn Cán Vợt Yonex AC102EX (Vỉ 3 cuộn)', 180000, 'quan_can_ac102_3.jpg', N'Màu Vàng, Vỉ 3 cuộn', N'Độ bám tay tốt, mềm mại, thấm hút mồ hôi hiệu quả', 4, 6, 5),
(30, N'Quấn Cán Vải Yonex AC402EX', 55000, 'quan_can_vai_ac402.jpg', N'Màu Đỏ, 1 cuộn', N'Phù hợp cho người ra nhiều mồ hôi tay, chất liệu cotton dày êm', 4, 6, 5),
(31, N'Ống Cầu Lông Hải Yến S90', 275000, 'cau_haiyen_s90.jpg', N'Hộp 12 quả, tốc độ 77', N'Cầu thi đấu phong trào phổ biến, quỹ đạo bay ổn định', 4, 5, 4),
(32, N'Ống Cầu Lông Yonex AS-30', 680000, 'cau_yonex_as30.jpg', N'Hộp 12 quả, lông ngỗng', N'Cầu tiêu chuẩn thi đấu quốc tế, cực bền và bay chuẩn xác', 4, 5, 4);
GO


-- BẢNG 05: Tinh
INSERT INTO Tinh (MaTinh, TenTinh) VALUES
(1, N'Tỉnh Khánh Hòa'),
(2, N'Thành phố Hà Nội'),
(3, N'Thành phố Huế'),
(4, N'Tỉnh Quảng Ninh'),
(5, N'Tỉnh Cao Bằng'),
(6, N'Tỉnh Lạng Sơn'),
(7, N'Tỉnh Lai Châu'),
(8, N'Tỉnh Điện Biên'),
(9, N'Tỉnh Sơn La'),
(10, N'Tỉnh Thanh Hóa'),
(11, N'Tỉnh Nghệ An'),
(12, N'Tỉnh Hà Tĩnh'),
(13, N'Tỉnh Tuyên Quang'),
(14, N'Tỉnh Lào Cai'),
(15, N'Tỉnh Thái Nguyên'),
(16, N'Tỉnh Phú Thọ'),
(17, N'Tỉnh Bắc Ninh'),
(18, N'Tỉnh Hưng Yên'),
(19, N'Thành phố Hải Phòng'),
(20, N'Tỉnh Ninh Bình'),
(21, N'Tỉnh Quảng Trị'),
(22, N'Thành phố Đà Nẵng'),
(23, N'Tỉnh Quảng Ngãi'),
(24, N'Tỉnh Gia Lai'),
(25, N'Tỉnh Lâm Đồng'),
(26, N'Tỉnh Đắk Lắk'),
(27, N'Thành phố Hồ Chí Minh'),
(28, N'Tỉnh Đồng Nai'),
(29, N'Tỉnh Tây Ninh'),
(30, N'Thành phố Cần Thơ'),
(31, N'Tỉnh Vĩnh Long'),
(32, N'Tỉnh Đồng Tháp'),
(33, N'Tỉnh Cà Mau'),
(34, N'Tỉnh An Giang');
GO

-- BẢNG 06: XaPhuong
-- Bổ sung đủ 5 mã địa phương để đáp ứng khóa ngoại của KhachHang, NhaCC và DonBH.
INSERT INTO XaPhuong (MaXP, TenXP, MaTinh) VALUES
(1, N'Phường Vĩnh Hải', 1),
(2, N'Phường Vạn Thắng', 1),
(3, N'Phường Lộc Thọ', 1),
(4, N'Phường Hoàn Kiếm', 2),
(5, N'Phường Hồng Bàng', 19);
GO

-- BẢNG 07: PhongBan
INSERT INTO PhongBan (MaPB, TenPB) VALUES
(1, N'Ban Quản Trị'),
(2, N'Phòng Kinh Doanh');
GO

-- BẢNG 08: NhanVien
INSERT INTO NhanVien (MaNV, HoNV, TenNV, DienThoai, Email, TenDN, MatKhau, AnhNV, MaPB) VALUES
(1, N'Nguyễn Ngọc', N'Nhu', '0374019051', 'nhu.nn@gmail.com', 'admin', '123456', NULL, 1),
(2, N'Lê Thị', N'Hoa', '0905222333', 'hoa.lt@gmail.com', 'nhanvien1', '123456', NULL, 2),
(3, N'Phạm Minh', N'Tuấn', '0905444555', 'tuan.pm@gmail.com', 'nhanvien2', '123456', NULL, 2),
(4, N'Đỗ Ngọc', N'Mai', '0905666777', 'mai.dn@gmail.com', 'nhanvien3', '123456', NULL, 2),
(5, N'Nguyễn Văn', N'An', '0905111222', 'an.nv@gmail.com', 'nhanvien4', '123456', NULL, 2),
(6, N'Trần Thị', N'Lan', '0905333444', 'lan.tt@gmail.com', 'nhanvien5', '123456', NULL, 2),
(7, N'Võ Minh', N'Khang', '0905777888', 'khang.vm@gmail.com', 'nhanvien6', '123456', NULL, 2);
GO

-- BẢNG 09: Quyen
INSERT INTO Quyen (MaQuyen, TenQuyen, MoTa) VALUES
(1, N'Quản trị viên', N'Toàn quyền quản lý hệ thống'),
(2, N'Nhân viên bán hàng', N'Quản lý đơn bán hàng, khách hàng và sản phẩm');
GO

-- BẢNG 10: PhanQuyen
-- Một Admin duy nhất (MaNV = 1)
INSERT INTO PhanQuyen (MaQuyen, MaNV) VALUES
(1, 1),
(2, 2),
(2, 3),
(2, 4);
GO

-- BẢNG 11: NhaCC
INSERT INTO NhaCC (MaNCC, TenNCC, DienThoai, Email, DiaChi, MaXP) VALUES
(1, N'Công ty Thể Thao Yonex Việt Nam', '02838123456', 'contact@yonex.vn', N'12 Nguyễn Đình Chiểu', 1),
(2, N'Công ty Thể Thao Victor Việt Nam', '02834658130', 'contact@victor.vn', N'45 Phố Huế, Hà Nội', 2),
(3, N'Công ty TNHH Thể Thao Lining Việt Nam', '02839998888', 'info@lining.vn', N'88 Lê Lợi, Nha Trang', 3);
GO

-- BẢNG 12: DonMH
INSERT INTO DonMH (MaDMH, NgayDat, NgayGiao, MaNV, MaNCC) VALUES
(1, '2026-12-01', '2026-12-03', 1, 1),
(2, '2026-12-02', '2026-12-04', 2, 2),
(3, '2026-12-03', '2026-12-06', 3, 3);
GO

-- BẢNG 13: CTMH
INSERT INTO CTMH (MaDMH, MaSP, SLM, DGM) VALUES
(1, 1, 10, 3500000),
(1, 3, 8, 2500000),
(2, 2, 12, 1650000),
(3, 4, 30, 195000);
GO

-- BẢNG 14: KhachHang
INSERT INTO KhachHang (MaKH, HoKH, TenKH, DienThoai, Email, DiaChi, MaXP, TenDN, MatKhau) VALUES
(1, N'Nguyễn Hoàng', N'Phúc', '0911222333', 'phuc.nh@gmail.com', N'12 Lê Thánh Tôn', 1, 'khach1', '123456'),
(2, N'Trần Minh', N'Quân', '0988333444', 'quan.tm@gmail.com', N'25 Nguyễn Trãi', 2, 'khach2', '123456'),
(3, N'Lê Ngọc', N'Thảo', '0933555666', 'thao.ln@gmail.com', N'68 Yersin', 3, 'khach3', '123456'),
(4, N'Phạm Gia', N'Huy', '0909888777', 'huy.pg@gmail.com', N'102 Điện Biên Phủ', 4, 'khach4', '123456'),
(5, N'Đặng Thùy', N'Dương', '0977666555', 'duong.dt@gmail.com', N'36 Nguyễn Thiện Thuật', 5, 'khach5', '123456');
GO

-- BẢNG 15: DonBH
INSERT INTO DonBH (MaDBH, NgayDat, NgayGiao, DCGH, MaXP, MaNV, MaKH, TrangThai, LyDoHuy) VALUES
(1, '2026-12-03', '2026-12-05', N'45 Phạm Văn Đồng', 1, 2, 1, N'Đã giao thành công', NULL),
(2, '2026-12-04', '2026-12-06', N'117A Hoàng Văn Thụ', 2, 3, 2, N'Đang giao hàng', NULL),
(3, '2026-12-05', '2026-12-07', N'28 Trần Phú', 3, 4, 3, N'Chờ xác nhận', NULL);
GO

-- BẢNG 16: CTBH
INSERT INTO CTBH (MaDBH, MaSP, SLB, DGB) VALUES
(1, 1, 2, 4350000),
(1, 5, 2, 180000),
(2, 2, 1, 2150000),
(3, 3, 1, 3200000);
GO


-- =====================================================
-- 5. TRUY VẤN KIỂM TRA DỮ LIỆU
-- =====================================================

-- Bảng 01 -> 04: Cụm sản phẩm
SELECT * FROM DonViTinh;
SELECT * FROM NhomSP;
SELECT * FROM LoaiSP;
SELECT * FROM SanPham;

-- Bảng 05 -> 06: Cụm địa giới
SELECT * FROM Tinh;
SELECT * FROM XaPhuong;

-- Bảng 07 -> 10: Cụm nhân sự và phân quyền
SELECT * FROM PhongBan;
SELECT * FROM NhanVien;
SELECT * FROM Quyen;
SELECT * FROM PhanQuyen;

-- Bảng 11 -> 13: Cụm nhà cung cấp và mua hàng
SELECT * FROM NhaCC;
SELECT * FROM DonMH;
SELECT * FROM CTMH;

-- Bảng 14 -> 16: Cụm khách hàng và bán hàng
SELECT * FROM KhachHang;
SELECT * FROM DonBH;
SELECT * FROM CTBH;
GO


-- =====================================================
-- 6. KIỂM TRA SỐ LƯỢNG BẢN GHI
-- =====================================================
/*
SELECT N'DonViTinh' AS TenBang, COUNT(*) AS SoLuong FROM DonViTinh
UNION ALL SELECT N'NhomSP', COUNT(*) FROM NhomSP
UNION ALL SELECT N'LoaiSP', COUNT(*) FROM LoaiSP
UNION ALL SELECT N'SanPham', COUNT(*) FROM SanPham
UNION ALL SELECT N'Tinh', COUNT(*) FROM Tinh
UNION ALL SELECT N'XaPhuong', COUNT(*) FROM XaPhuong
UNION ALL SELECT N'PhongBan', COUNT(*) FROM PhongBan
UNION ALL SELECT N'NhanVien', COUNT(*) FROM NhanVien
UNION ALL SELECT N'Quyen', COUNT(*) FROM Quyen
UNION ALL SELECT N'PhanQuyen', COUNT(*) FROM PhanQuyen
UNION ALL SELECT N'NhaCC', COUNT(*) FROM NhaCC
UNION ALL SELECT N'DonMH', COUNT(*) FROM DonMH
UNION ALL SELECT N'CTMH', COUNT(*) FROM CTMH
UNION ALL SELECT N'KhachHang', COUNT(*) FROM KhachHang
UNION ALL SELECT N'DonBH', COUNT(*) FROM DonBH
UNION ALL SELECT N'CTBH', COUNT(*) FROM CTBH;
GO  */

SELECT 
    sp.MaSP AS [Mã SP],
    sp.TenSP AS [Tên Sản Phẩm],
    sp.DonGia AS [Đơn Giá (VNĐ)],
    dvt.TenDVT AS [Đơn Vị Tính],
    lsp.TenLSP AS [Loại Sản Phẩm],
    nsp.TenNSP AS [Nhóm Sản Phẩm],
    sp.MoTaTT AS [Mô Tả Tóm Tắt]
FROM SanPham sp
INNER JOIN DonViTinh dvt 
    ON sp.MaDV = dvt.MaDV
INNER JOIN LoaiSP lsp 
    ON sp.MaLSP = lsp.MaLSP
INNER JOIN NhomSP nsp 
    ON lsp.MaNSP = nsp.MaNSP;
GO




-- ====================================
-- Thủ tục Đơn vị tính
-- 1. Danh sách đơn vị tính
CREATE OR ALTER PROC DonViTinh_DS
AS
BEGIN
    SELECT MaDV, TenDVT FROM DonViTinh;
END;
GO

-- 2. Chi tiết đơn vị tính
CREATE OR ALTER PROC DonViTinh_CT
    @MaDV TINYINT
AS
BEGIN
    SELECT MaDV, TenDVT FROM DonViTinh WHERE MaDV = @MaDV;
END;
GO

-- 3. Thêm đơn vị tính (tự động sinh mã)
CREATE OR ALTER PROC DonViTinh_Them
    @TenDVT NVARCHAR(20)
AS
BEGIN
    DECLARE @MaDV TINYINT = 1;

    WHILE EXISTS (SELECT 1 FROM DonViTinh WHERE MaDV = @MaDV)
    BEGIN
        IF @MaDV = 255
        BEGIN
            RAISERROR (N'Đã hết mã đơn vị tính!', 16, 1);
            RETURN;
        END;
        SET @MaDV = @MaDV + 1;
    END;

    INSERT INTO DonViTinh (MaDV, TenDVT)
    VALUES (@MaDV, @TenDVT);
END;
GO

-- 4. Sửa đơn vị tính
CREATE OR ALTER PROC DonViTinh_Sua
    @MaDV TINYINT,
    @TenDVT NVARCHAR(20)
AS
BEGIN
    UPDATE DonViTinh SET TenDVT = @TenDVT WHERE MaDV = @MaDV;
END;
GO

-- 5. Xóa đơn vị tính
CREATE OR ALTER PROC DonViTinh_Xoa
    @MaDV TINYINT
AS
BEGIN
    DELETE FROM DonViTinh WHERE MaDV = @MaDV;
END;
GO


-- =============================================
-- 2. THỦ TỤC CHO BẢNG NHÓM SẢN PHẨM (NhomSP)
-- 1. Danh sách nhóm sản phẩm
CREATE OR ALTER PROC NhomSP_DS
AS
BEGIN
    SELECT MaNSP, TenNSP FROM NhomSP;
END;
GO

-- 2. Chi tiết nhóm sản phẩm
CREATE OR ALTER PROC NhomSP_CT
    @MaNSP TINYINT
AS
BEGIN
    SELECT MaNSP, TenNSP FROM NhomSP WHERE MaNSP = @MaNSP;
END;
GO

-- 3. Thêm nhóm sản phẩm
CREATE OR ALTER PROC NhomSP_Them
    @TenNSP NVARCHAR(100)
AS
BEGIN
    DECLARE @MaNSP TINYINT = 1;

    WHILE EXISTS (SELECT 1 FROM NhomSP WHERE MaNSP = @MaNSP)
    BEGIN
        IF @MaNSP = 255
        BEGIN
            RAISERROR (N'Đã hết mã nhóm sản phẩm!', 16, 1);
            RETURN;
        END;
        SET @MaNSP = @MaNSP + 1;
    END;

    INSERT INTO NhomSP (MaNSP, TenNSP)
    VALUES (@MaNSP, @TenNSP);
END;
GO

-- 4. Sửa nhóm sản phẩm
CREATE OR ALTER PROC NhomSP_Sua
    @MaNSP TINYINT,
    @TenNSP NVARCHAR(100)
AS
BEGIN
    UPDATE NhomSP SET TenNSP = @TenNSP WHERE MaNSP = @MaNSP;
END;
GO

-- 5. Xóa nhóm sản phẩm
CREATE OR ALTER PROC NhomSP_Xoa
    @MaNSP TINYINT
AS
BEGIN
    DELETE FROM NhomSP WHERE MaNSP = @MaNSP;
END;
GO


-- =============================================
-- 3. THỦ TỤC CHO BẢNG LOẠI SẢN PHẨM (LoaiSP)
-- 1. Danh sách loại sản phẩm
CREATE OR ALTER PROC LoaiSP_DS
AS
BEGIN
    SELECT MaLSP, TenLSP, MaNSP FROM LoaiSP;
END;
GO

-- 2. Chi tiết loại sản phẩm
CREATE OR ALTER PROC LoaiSP_CT
    @MaLSP TINYINT
AS
BEGIN
    SELECT MaLSP, TenLSP, MaNSP FROM LoaiSP WHERE MaLSP = @MaLSP;
END;
GO

-- 3. Thêm loại sản phẩm
CREATE OR ALTER PROC LoaiSP_Them
    @TenLSP NVARCHAR(100),
    @MaNSP TINYINT
AS
BEGIN
    DECLARE @MaLSP TINYINT = 1;

    WHILE EXISTS (SELECT 1 FROM LoaiSP WHERE MaLSP = @MaLSP)
    BEGIN
        IF @MaLSP = 255
        BEGIN
            RAISERROR (N'Đã hết mã loại sản phẩm!', 16, 1);
            RETURN;
        END;
        SET @MaLSP = @MaLSP + 1;
    END;

    INSERT INTO LoaiSP (MaLSP, TenLSP, MaNSP)
    VALUES (@MaLSP, @TenLSP, @MaNSP);
END;
GO

-- 4. Sửa loại sản phẩm
CREATE OR ALTER PROC LoaiSP_Sua
    @MaLSP TINYINT,
    @TenLSP NVARCHAR(100),
    @MaNSP TINYINT
AS
BEGIN
    UPDATE LoaiSP
    SET TenLSP = @TenLSP, MaNSP = @MaNSP
    WHERE MaLSP = @MaLSP;
END;
GO

-- 5. Xóa loại sản phẩm
CREATE OR ALTER PROC LoaiSP_Xoa
    @MaLSP TINYINT
AS
BEGIN
    DELETE FROM LoaiSP WHERE MaLSP = @MaLSP;
END;
GO


-- =============================================
-- 4. THỦ TỤC CHO BẢNG SẢN PHẨM (SanPham)
-- 1. Danh sách sản phẩm
CREATE OR ALTER PROC SanPham_DS
AS
BEGIN
    SELECT * FROM SanPham;
END;
GO

-- 2. Chi tiết sản phẩm
CREATE OR ALTER PROC SanPham_CT
    @MaSP TINYINT
AS
BEGIN
    SELECT * FROM SanPham WHERE MaSP = @MaSP;
END;
GO

-- 3. Thêm sản phẩm
CREATE OR ALTER PROC SanPham_Them
    @TenSP NVARCHAR(40),
    @DonGia MONEY,
    @AnhDD NVARCHAR(100),
    @MoTaTT NVARCHAR(100),
    @ThongTinCT NTEXT,
    @MaNSP TINYINT,
    @MaLSP TINYINT,
    @MaDV TINYINT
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
        (MaSP, TenSP, DonGia, AnhDD, MoTaTT, ThongTinCT, MaNSP, MaLSP, MaDV)
    VALUES
        (@MaSP, @TenSP, @DonGia, @AnhDD, @MoTaTT, @ThongTinCT, @MaNSP, @MaLSP, @MaDV);
END;
GO

-- 4. Sửa sản phẩm
CREATE OR ALTER PROC SanPham_Sua
    @MaSP TINYINT,
    @TenSP NVARCHAR(40),
    @DonGia MONEY,
    @AnhDD NVARCHAR(100),
    @MoTaTT NVARCHAR(100),
    @ThongTinCT NTEXT,
    @MaNSP TINYINT,
    @MaLSP TINYINT,
    @MaDV TINYINT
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
        MaDV = @MaDV
    WHERE MaSP = @MaSP;
END;
GO

-- 5. Xóa sản phẩm
CREATE OR ALTER PROC SanPham_Xoa
    @MaSP TINYINT
AS
BEGIN
    DELETE FROM SanPham WHERE MaSP = @MaSP;
END;
GO


-- =============================================
-- 5. THỦ TỤC CHO BẢNG TỈNH (Tinh)
-- =============================================
CREATE OR ALTER PROC Tinh_DS
AS
BEGIN
    SELECT MaTinh, TenTinh FROM Tinh;
END;
GO

CREATE OR ALTER PROC Tinh_CT
    @MaTinh TINYINT
AS
BEGIN
    SELECT MaTinh, TenTinh FROM Tinh WHERE MaTinh = @MaTinh;
END;
GO

CREATE OR ALTER PROC Tinh_Them
    @TenTinh NVARCHAR(50)
AS
BEGIN
    DECLARE @MaTinh TINYINT = 1;
    WHILE EXISTS (SELECT 1 FROM Tinh WHERE MaTinh = @MaTinh)
    BEGIN
        IF @MaTinh = 255
        BEGIN
            RAISERROR (N'Đã hết mã tỉnh!', 16, 1);
            RETURN;
        END;
        SET @MaTinh = @MaTinh + 1;
    END;

    INSERT INTO Tinh (MaTinh, TenTinh)
    VALUES (@MaTinh, @TenTinh);
END;
GO

CREATE OR ALTER PROC Tinh_Sua
    @MaTinh TINYINT,
    @TenTinh NVARCHAR(50)
AS
BEGIN
    UPDATE Tinh SET TenTinh = @TenTinh WHERE MaTinh = @MaTinh;
END;
GO

CREATE OR ALTER PROC Tinh_Xoa
    @MaTinh TINYINT
AS
BEGIN
    DELETE FROM Tinh WHERE MaTinh = @MaTinh;
END;
GO


-- =============================================
-- 6. THỦ TỤC CHO BẢNG XÃ PHƯỜNG (XaPhuong)
-- =============================================
CREATE OR ALTER PROC XaPhuong_DS
AS
BEGIN
    SELECT MaXP, TenXP, MaTinh FROM XaPhuong;
END;
GO

CREATE OR ALTER PROC XaPhuong_CT
    @MaXP TINYINT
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
    DECLARE @MaXP TINYINT = 1;
    WHILE EXISTS (SELECT 1 FROM XaPhuong WHERE MaXP = @MaXP)
    BEGIN
        IF @MaXP = 255
        BEGIN
            RAISERROR (N'Đã hết mã xã phường!', 16, 1);
            RETURN;
        END;
        SET @MaXP = @MaXP + 1;
    END;

    INSERT INTO XaPhuong (MaXP, TenXP, MaTinh)
    VALUES (@MaXP, @TenXP, @MaTinh);
END;
GO

CREATE OR ALTER PROC XaPhuong_Sua
    @MaXP TINYINT,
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
    @MaXP TINYINT
AS
BEGIN
    DELETE FROM XaPhuong WHERE MaXP = @MaXP;
END;
GO


-- =============================================
-- 7. THỦ TỤC CHO BẢNG PHÒNG BAN (PhongBan)
-- =============================================
CREATE OR ALTER PROC PhongBan_DS
AS
BEGIN
    SELECT MaPB, TenPB FROM PhongBan;
END;
GO

CREATE OR ALTER PROC PhongBan_CT
    @MaPB TINYINT
AS
BEGIN
    SELECT MaPB, TenPB FROM PhongBan WHERE MaPB = @MaPB;
END;
GO

CREATE OR ALTER PROC PhongBan_Them
    @TenPB NVARCHAR(50)
AS
BEGIN
    DECLARE @MaPB TINYINT = 1;
    WHILE EXISTS (SELECT 1 FROM PhongBan WHERE MaPB = @MaPB)
    BEGIN
        IF @MaPB = 255
        BEGIN
            RAISERROR (N'Đã hết mã phòng ban!', 16, 1);
            RETURN;
        END;
        SET @MaPB = @MaPB + 1;
    END;

    INSERT INTO PhongBan (MaPB, TenPB)
    VALUES (@MaPB, @TenPB);
END;
GO

CREATE OR ALTER PROC PhongBan_Sua
    @MaPB TINYINT,
    @TenPB NVARCHAR(50)
AS
BEGIN
    UPDATE PhongBan SET TenPB = @TenPB WHERE MaPB = @MaPB;
END;
GO

CREATE OR ALTER PROC PhongBan_Xoa
    @MaPB TINYINT
AS
BEGIN
    DELETE FROM PhongBan WHERE MaPB = @MaPB;
END;
GO


-- =============================================
-- 8. THỦ TỤC CHO BẢNG NHÂN VIÊN (NhanVien)
-- =============================================
CREATE OR ALTER PROC NhanVien_DS
AS
BEGIN
    SELECT * FROM NhanVien;
END;
GO

CREATE OR ALTER PROC NhanVien_CT
    @MaNV TINYINT
AS
BEGIN
    SELECT * FROM NhanVien WHERE MaNV = @MaNV;
END;
GO

CREATE OR ALTER PROC NhanVien_Them
    @HoNV NVARCHAR(30),
    @TenNV NVARCHAR(20),
    @DienThoai VARCHAR(15),
    @Email VARCHAR(100),
    @TenDN VARCHAR(50),
    @MatKhau VARCHAR(100),
    @AnhNV NVARCHAR(100),
    @MaPB TINYINT
AS
BEGIN
    DECLARE @MaNV TINYINT = 1;
    WHILE EXISTS (SELECT 1 FROM NhanVien WHERE MaNV = @MaNV)
    BEGIN
        IF @MaNV = 255
        BEGIN
            RAISERROR (N'Đã hết mã nhân viên!', 16, 1);
            RETURN;
        END;
        SET @MaNV = @MaNV + 1;
    END;

    INSERT INTO NhanVien (MaNV, HoNV, TenNV, DienThoai, Email, TenDN, MatKhau, AnhNV, MaPB)
    VALUES (@MaNV, @HoNV, @TenNV, @DienThoai, @Email, @TenDN, @MatKhau, @AnhNV, @MaPB);
END;
GO

CREATE OR ALTER PROC NhanVien_Sua
    @MaNV TINYINT,
    @HoNV NVARCHAR(30),
    @TenNV NVARCHAR(20),
    @DienThoai VARCHAR(15),
    @Email VARCHAR(100),
    @TenDN VARCHAR(50),
    @MatKhau VARCHAR(100),
    @AnhNV NVARCHAR(100),
    @MaPB TINYINT
AS
BEGIN
    UPDATE NhanVien
    SET HoNV = @HoNV,
        TenNV = @TenNV,
        DienThoai = @DienThoai,
        Email = @Email,
        TenDN = @TenDN,
        MatKhau = @MatKhau,
        AnhNV = @AnhNV,
        MaPB = @MaPB
    WHERE MaNV = @MaNV;
END;
GO

CREATE OR ALTER PROC NhanVien_Xoa
    @MaNV TINYINT
AS
BEGIN
    DELETE FROM NhanVien WHERE MaNV = @MaNV;
END;
GO

-- Thủ tục kiểm tra đăng nhập Nhân viên
CREATE OR ALTER PROC NhanVien_DangNhap
    @TenDN VARCHAR(50),
    @MatKhau VARCHAR(100)
AS
BEGIN
    SELECT * FROM NhanVien WHERE TenDN = @TenDN AND MatKhau = @MatKhau;
END;
GO


-- =============================================
-- 9. THỦ TỤC CHO BẢNG QUYỀN (Quyen)
-- =============================================
CREATE OR ALTER PROC Quyen_DS
AS
BEGIN
    SELECT MaQuyen, TenQuyen, MoTa FROM Quyen;
END;
GO

CREATE OR ALTER PROC Quyen_CT
    @MaQuyen TINYINT
AS
BEGIN
    SELECT MaQuyen, TenQuyen, MoTa FROM Quyen WHERE MaQuyen = @MaQuyen;
END;
GO

CREATE OR ALTER PROC Quyen_Them
    @TenQuyen NVARCHAR(50),
    @MoTa NVARCHAR(200)
AS
BEGIN
    DECLARE @MaQuyen TINYINT = 1;
    WHILE EXISTS (SELECT 1 FROM Quyen WHERE MaQuyen = @MaQuyen)
    BEGIN
        IF @MaQuyen = 255
        BEGIN
            RAISERROR (N'Đã hết mã quyền!', 16, 1);
            RETURN;
        END;
        SET @MaQuyen = @MaQuyen + 1;
    END;

    INSERT INTO Quyen (MaQuyen, TenQuyen, MoTa)
    VALUES (@MaQuyen, @TenQuyen, @MoTa);
END;
GO

CREATE OR ALTER PROC Quyen_Sua
    @MaQuyen TINYINT,
    @TenQuyen NVARCHAR(50),
    @MoTa NVARCHAR(200)
AS
BEGIN
    UPDATE Quyen
    SET TenQuyen = @TenQuyen, MoTa = @MoTa
    WHERE MaQuyen = @MaQuyen;
END;
GO

CREATE OR ALTER PROC Quyen_Xoa
    @MaQuyen TINYINT
AS
BEGIN
    DELETE FROM Quyen WHERE MaQuyen = @MaQuyen;
END;
GO


-- =============================================
-- 10. THỦ TỤC CHO BẢNG PHÂN QUYỀN (PhanQuyen)
-- (Khóa chính tổ hợp: MaQuyen, MaNV)
-- =============================================
CREATE OR ALTER PROC PhanQuyen_DS
AS
BEGIN
    SELECT MaQuyen, MaNV FROM PhanQuyen;
END;
GO

CREATE OR ALTER PROC PhanQuyen_TheoNV
    @MaNV TINYINT
AS
BEGIN
    SELECT MaQuyen, MaNV
    FROM PhanQuyen
    WHERE MaNV = @MaNV;
END;
GO

CREATE OR ALTER PROC PhanQuyen_Them
    @MaQuyen TINYINT,
    @MaNV TINYINT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM PhanQuyen WHERE MaQuyen = @MaQuyen AND MaNV = @MaNV)
    BEGIN
        INSERT INTO PhanQuyen (MaQuyen, MaNV)
        VALUES (@MaQuyen, @MaNV);
    END;
END;
GO

CREATE OR ALTER PROC PhanQuyen_Xoa
    @MaQuyen TINYINT,
    @MaNV TINYINT
AS
BEGIN
    DELETE FROM PhanQuyen WHERE MaQuyen = @MaQuyen AND MaNV = @MaNV;
END;
GO


-- =============================================
-- 11. THỦ TỤC CHO BẢNG NHÀ CUNG CẤP (NhaCC)
-- =============================================
CREATE OR ALTER PROC NhaCC_DS
AS
BEGIN
    SELECT * FROM NhaCC;
END;
GO

CREATE OR ALTER PROC NhaCC_CT
    @MaNCC TINYINT
AS
BEGIN
    SELECT * FROM NhaCC WHERE MaNCC = @MaNCC;
END;
GO

CREATE OR ALTER PROC NhaCC_Them
    @TenNCC NVARCHAR(100),
    @DienThoai VARCHAR(15),
    @Email VARCHAR(100),
    @DiaChi NVARCHAR(150),
    @MaXP TINYINT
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
    @MaXP TINYINT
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

CREATE OR ALTER PROC NhaCC_Xoa
    @MaNCC TINYINT
AS
BEGIN
    DELETE FROM NhaCC WHERE MaNCC = @MaNCC;
END;
GO


-- =============================================
-- 12. THỦ TỤC CHO BẢNG ĐƠN MUA HÀNG (DonMH)
-- =============================================
CREATE OR ALTER PROC DonMH_DS
AS
BEGIN
    SELECT * FROM DonMH;
END;
GO

CREATE OR ALTER PROC DonMH_CT
    @MaDMH TINYINT
AS
BEGIN
    SELECT * FROM DonMH WHERE MaDMH = @MaDMH;
END;
GO

CREATE OR ALTER PROC DonMH_Them
    @NgayDat DATETIME,
    @NgayGiao DATETIME,
    @MaNV TINYINT,
    @MaNCC TINYINT
AS
BEGIN
    DECLARE @MaDMH TINYINT = 1;
    WHILE EXISTS (SELECT 1 FROM DonMH WHERE MaDMH = @MaDMH)
    BEGIN
        IF @MaDMH = 255
        BEGIN
            RAISERROR (N'Đã hết mã đơn mua hàng!', 16, 1);
            RETURN;
        END;
        SET @MaDMH = @MaDMH + 1;
    END;

    INSERT INTO DonMH (MaDMH, NgayDat, NgayGiao, MaNV, MaNCC)
    VALUES (@MaDMH, ISNULL(@NgayDat, GETDATE()), @NgayGiao, @MaNV, @MaNCC);

    SELECT @MaDMH AS MaDMHMoi;
END;
GO

CREATE OR ALTER PROC DonMH_Sua
    @MaDMH TINYINT,
    @NgayDat DATETIME,
    @NgayGiao DATETIME,
    @MaNV TINYINT,
    @MaNCC TINYINT
AS
BEGIN
    UPDATE DonMH
    SET NgayDat = @NgayDat,
        NgayGiao = @NgayGiao,
        MaNV = @MaNV,
        MaNCC = @MaNCC
    WHERE MaDMH = @MaDMH;
END;
GO

CREATE OR ALTER PROC DonMH_Xoa
    @MaDMH TINYINT
AS
BEGIN
    DELETE FROM CTMH WHERE MaDMH = @MaDMH;
    DELETE FROM DonMH WHERE MaDMH = @MaDMH;
END;
GO


-- =============================================
-- 13. THỦ TỤC CHO BẢNG CHI TIẾT MUA HÀNG (CTMH)
-- (Khóa chính tổ hợp: MaDMH, MaSP)
-- =============================================
CREATE OR ALTER PROC CTMH_DS
    @MaDMH TINYINT
AS
BEGIN
    SELECT ct.MaDMH, ct.MaSP, sp.TenSP, ct.SLM, ct.DGM
    FROM CTMH ct
    INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
    WHERE ct.MaDMH = @MaDMH;
END;
GO

CREATE OR ALTER PROC CTMH_Them
    @MaDMH TINYINT,
    @MaSP TINYINT,
    @SLM INT,
    @DGM MONEY
AS
BEGIN
    IF EXISTS (SELECT 1 FROM CTMH WHERE MaDMH = @MaDMH AND MaSP = @MaSP)
        UPDATE CTMH SET SLM = SLM + @SLM, DGM = @DGM WHERE MaDMH = @MaDMH AND MaSP = @MaSP;
    ELSE
        INSERT INTO CTMH (MaDMH, MaSP, SLM, DGM) VALUES (@MaDMH, @MaSP, @SLM, @DGM);
END;
GO

CREATE OR ALTER PROC CTMH_Sua
    @MaDMH TINYINT,
    @MaSP TINYINT,
    @SLM INT,
    @DGM MONEY
AS
BEGIN
    UPDATE CTMH
    SET SLM = @SLM, DGM = @DGM
    WHERE MaDMH = @MaDMH AND MaSP = @MaSP;
END;
GO

CREATE OR ALTER PROC CTMH_Xoa
    @MaDMH TINYINT,
    @MaSP TINYINT
AS
BEGIN
    DELETE FROM CTMH WHERE MaDMH = @MaDMH AND MaSP = @MaSP;
END;
GO


-- =============================================
-- 14. THỦ TỤC CHO BẢNG KHÁCH HÀNG (KhachHang)
-- =============================================
CREATE OR ALTER PROC KhachHang_DS
AS
BEGIN
    SELECT * FROM KhachHang;
END;
GO

CREATE OR ALTER PROC KhachHang_CT
    @MaKH TINYINT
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
    @MaXP TINYINT,
    @TenDN VARCHAR(50),
    @MatKhau VARCHAR(100)
AS
BEGIN
    DECLARE @MaKH TINYINT = 1;
    WHILE EXISTS (SELECT 1 FROM KhachHang WHERE MaKH = @MaKH)
    BEGIN
        IF @MaKH = 255
        BEGIN
            RAISERROR (N'Đã hết mã khách hàng!', 16, 1);
            RETURN;
        END;
        SET @MaKH = @MaKH + 1;
    END;

    INSERT INTO KhachHang (MaKH, HoKH, TenKH, DienThoai, Email, DiaChi, MaXP, TenDN, MatKhau)
    VALUES (@MaKH, @HoKH, @TenKH, @DienThoai, @Email, @DiaChi, @MaXP, @TenDN, @MatKhau);
END;
GO

CREATE OR ALTER PROC KhachHang_Sua
    @MaKH TINYINT,
    @HoKH NVARCHAR(30),
    @TenKH NVARCHAR(20),
    @DienThoai VARCHAR(15),
    @Email VARCHAR(100),
    @DiaChi NVARCHAR(150),
    @MaXP TINYINT,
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
    @MaKH TINYINT
AS
BEGIN
    DELETE FROM KhachHang WHERE MaKH = @MaKH;
END;
GO

-- Thủ tục kiểm tra đăng nhập Khách hàng
CREATE OR ALTER PROC KhachHang_DangNhap
    @TenDN VARCHAR(50),
    @MatKhau VARCHAR(100)
AS
BEGIN
    SELECT * FROM KhachHang WHERE TenDN = @TenDN AND MatKhau = @MatKhau;
END;
GO


-- =============================================
-- 15. THỦ TỤC CHO BẢNG ĐƠN BÁN HÀNG (DonBH)
-- =============================================
CREATE OR ALTER PROC DonBH_DS
AS
BEGIN
    SELECT * FROM DonBH;
END;
GO

CREATE OR ALTER PROC DonBH_CT
    @MaDBH TINYINT
AS
BEGIN
    SELECT * FROM DonBH WHERE MaDBH = @MaDBH;
END;
GO

CREATE OR ALTER PROC DonBH_Them
    @NgayDat DATETIME,
    @NgayGiao DATETIME,
    @DCGH NVARCHAR(150),
    @MaXP TINYINT,
    @MaNV TINYINT,
    @MaKH TINYINT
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

    INSERT INTO DonBH (MaDBH, NgayDat, NgayGiao, DCGH, MaXP, MaNV, MaKH, TrangThai, LyDoHuy)
    VALUES (@MaDBH, ISNULL(@NgayDat, GETDATE()), @NgayGiao, @DCGH, @MaXP, @MaNV, @MaKH, N'Chờ xác nhận', NULL);

    SELECT @MaDBH AS MaDBHMoi;
END;
GO

CREATE OR ALTER PROC DonBH_Sua
    @MaDBH TINYINT,
    @NgayDat DATETIME,
    @NgayGiao DATETIME,
    @DCGH NVARCHAR(150),
    @MaXP TINYINT,
    @MaNV TINYINT,
    @MaKH TINYINT,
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
    @MaDBH TINYINT,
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
    @MaDBH TINYINT,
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
    @MaDBH TINYINT
AS
BEGIN
    DELETE FROM CTBH WHERE MaDBH = @MaDBH;
    DELETE FROM DonBH WHERE MaDBH = @MaDBH;
END;
GO


-- =============================================
-- 16. THỦ TỤC CHO BẢNG CHI TIẾT BÁN HÀNG (CTBH)
-- (Khóa chính tổ hợp: MaDBH, MaSP)
-- =============================================
CREATE OR ALTER PROC CTBH_DS
    @MaDBH TINYINT
AS
BEGIN
    SELECT ct.MaDBH, ct.MaSP, sp.TenSP, ct.SLB, ct.DGB
    FROM CTBH ct
    INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
    WHERE ct.MaDBH = @MaDBH;
END;
GO

CREATE OR ALTER PROC CTBH_Them
    @MaDBH TINYINT,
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
    @MaDBH TINYINT,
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
    @MaDBH TINYINT,
    @MaSP TINYINT
AS
BEGIN
    DELETE FROM CTBH WHERE MaDBH = @MaDBH AND MaSP = @MaSP;
END;
GO


ALTER TABLE SanPham
ADD TrangThai BIT NOT NULL CONSTRAINT DF_SanPham_TrangThai DEFAULT 1;
GO





CREATE TABLE Voucher (
    MaVoucher INT IDENTITY(1,1) PRIMARY KEY,
    MaCode NVARCHAR(30) NOT NULL UNIQUE,          -- VD: YONEX6, SALE10
    TenVoucher NVARCHAR(100) NOT NULL,            -- VD: Giảm 6% Vợt Yonex
    PhanTramGiam INT NOT NULL CHECK (PhanTramGiam BETWEEN 1 AND 90),
    NgayBatDau DATETIME NOT NULL DEFAULT GETDATE(),
    NgayKetThuc DATETIME NOT NULL,
    TrangThai BIT NOT NULL DEFAULT 1,             -- 1: Đang bật, 0: Tắt
    MaSP TINYINT NULL,                            -- NULL = áp dụng tất cả SP; có mã = áp dụng riêng 1 SP
    CONSTRAINT FK_Voucher_SanPham FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
