using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using WebQLBH.Helpers;
using WebQLBH.Models;

namespace WebQLBH.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        #region --- KHAI BÁO 16 DBSET ---
        public DbSet<DonViTinh> DonViTinh { get; set; }
        public DbSet<NhomSP> NhomSP { get; set; }
        public DbSet<LoaiSP> LoaiSP { get; set; }
        public DbSet<SanPham> SanPham { get; set; }

        public DbSet<Tinh> Tinh { get; set; }
        public DbSet<XaPhuong> XaPhuong { get; set; }
        public DbSet<PhongBan> PhongBan { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }

        public DbSet<Quyen> Quyen { get; set; }
        public DbSet<PhanQuyen> PhanQuyen { get; set; }
        public DbSet<NhaCC> NhaCC { get; set; }
        public DbSet<DonMH> DonMH { get; set; }

        public DbSet<CTMH> CTMH { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<DonBH> DonBH { get; set; }
        public DbSet<CTBH> CTBH { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<PhanQuyen>().HasKey(x => new { x.MaQuyen, x.MaNV });
            modelBuilder.Entity<CTMH>().HasKey(x => new { x.MaDMH, x.MaSP });
            modelBuilder.Entity<CTBH>().HasKey(x => new { x.MaDBH, x.MaSP });
        }

        public DbSet<Voucher> Vouchers { get; set; }

        // Voucher đang hiệu lực đã đọc trong lần tải trang hiện tại (xem PricingHelper)
        internal List<Voucher>? VoucherHieuLucTam;


        // Helper thực thi Stored Procedure an toàn (tự đóng connection kể cả khi có ngoại lệ)
        private int ExecProcNonQuery(string procName, params SqlParameter[] parameters)
        {
            var conn = Database.GetDbConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = procName;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Transaction = Database.CurrentTransaction?.GetDbTransaction();
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            bool shouldClose = conn.State != ConnectionState.Open;
            if (shouldClose) Database.OpenConnection();
            try
            {
                return cmd.ExecuteNonQuery();
            }
            finally
            {
                if (shouldClose) Database.CloseConnection();
            }
        }

        private int ExecProcScalarInt(string procName, params SqlParameter[] parameters)
        {
            var conn = Database.GetDbConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = procName;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Transaction = Database.CurrentTransaction?.GetDbTransaction();
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            bool shouldClose = conn.State != ConnectionState.Open;
            if (shouldClose) Database.OpenConnection();
            try
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            finally
            {
                if (shouldClose) Database.CloseConnection();
            }
        }

        // Mã hóa các mật khẩu cũ còn lưu dạng chữ thường (gọi một lần khi khởi động)
        public void MaHoaMatKhauCu()
        {
            foreach (var nv in NhanVien.ToList())
                if (!PasswordHelper.DaMaHoa(nv.MatKhau)) nv.MatKhau = PasswordHelper.MaHoa(nv.MatKhau);
            foreach (var kh in KhachHang.ToList())
                if (!PasswordHelper.DaMaHoa(kh.MatKhau)) kh.MatKhau = PasswordHelper.MaHoa(kh.MatKhau);
            SaveChanges();
        }

        #region --- 01. DONVITINH CRUD ---
        public List<DonViTinh> DonViTinh_DS() =>
            DonViTinh.FromSqlRaw("EXEC DonViTinh_DS").ToList();

        public DonViTinh? DonViTinh_CT(byte maDV) =>
            DonViTinh.FromSqlRaw("EXEC DonViTinh_CT @MaDV", new SqlParameter("@MaDV", maDV))
                     .ToList().FirstOrDefault();

        public int DonViTinh_Them(DonViTinh dv) =>
            ExecProcNonQuery("DonViTinh_Them", new SqlParameter("@TenDVT", dv.TenDVT));

        public int DonViTinh_Sua(DonViTinh dv) =>
            ExecProcNonQuery("DonViTinh_Sua",
                new SqlParameter("@MaDV", dv.MaDV),
                new SqlParameter("@TenDVT", dv.TenDVT));

        public int DonViTinh_Xoa(byte maDV) =>
            ExecProcNonQuery("DonViTinh_Xoa", new SqlParameter("@MaDV", maDV));
        #endregion

        #region --- 02. NHOMSP CRUD ---
        public List<NhomSP> NhomSP_DS() =>
            NhomSP.FromSqlRaw("EXEC NhomSP_DS").ToList();

        public NhomSP? NhomSP_CT(byte maNSP) =>
            NhomSP.FromSqlRaw("EXEC NhomSP_CT @MaNSP", new SqlParameter("@MaNSP", maNSP))
                  .ToList().FirstOrDefault();

        public int NhomSP_Them(NhomSP nsp) =>
            ExecProcNonQuery("NhomSP_Them", new SqlParameter("@TenNSP", nsp.TenNSP));

        public int NhomSP_Sua(NhomSP nsp) =>
            ExecProcNonQuery("NhomSP_Sua",
                new SqlParameter("@MaNSP", nsp.MaNSP),
                new SqlParameter("@TenNSP", nsp.TenNSP));

        public int NhomSP_Xoa(byte maNSP) =>
            ExecProcNonQuery("NhomSP_Xoa", new SqlParameter("@MaNSP", maNSP));
        #endregion

        #region --- 03. LOAISP CRUD ---
        public List<LoaiSP> LoaiSP_DS()
        {
            var dsLoaiSP = LoaiSP.FromSqlRaw("EXEC LoaiSP_DS").ToList();
            var nhomSP = NhomSP_DS().ToDictionary(x => x.MaNSP);
            foreach (var item in dsLoaiSP) item.NhomSP = nhomSP.GetValueOrDefault(item.MaNSP);
            return dsLoaiSP;
        }

        public LoaiSP? LoaiSP_CT(byte maLSP)
        {
            var loaiSP = LoaiSP.FromSqlRaw("EXEC LoaiSP_CT @MaLSP", new SqlParameter("@MaLSP", maLSP))
                               .ToList().FirstOrDefault();
            if (loaiSP != null) loaiSP.NhomSP = NhomSP_CT(loaiSP.MaNSP);
            return loaiSP;
        }

        public int LoaiSP_Them(LoaiSP model) =>
            ExecProcNonQuery("LoaiSP_Them",
                new SqlParameter("@TenLSP", model.TenLSP),
                new SqlParameter("@MaNSP", model.MaNSP));

        public int LoaiSP_Sua(LoaiSP model) =>
            ExecProcNonQuery("LoaiSP_Sua",
                new SqlParameter("@MaLSP", model.MaLSP),
                new SqlParameter("@TenLSP", model.TenLSP),
                new SqlParameter("@MaNSP", model.MaNSP));

        public int LoaiSP_Xoa(byte maLSP) =>
            ExecProcNonQuery("LoaiSP_Xoa", new SqlParameter("@MaLSP", maLSP));
        #endregion

        #region --- 04. SANPHAM CRUD ---
        public List<SanPham> SanPham_DS()
        {
            var dsSanPham = SanPham.FromSqlRaw("EXEC SanPham_DS").ToList();
            var nhomSP = NhomSP_DS().ToDictionary(x => x.MaNSP);
            var loaiSP = LoaiSP_DS().ToDictionary(x => x.MaLSP);
            var donViTinh = DonViTinh_DS().ToDictionary(x => x.MaDV);
            foreach (var item in dsSanPham)
            {
                item.NhomSP = nhomSP.GetValueOrDefault(item.MaNSP);
                item.LoaiSP = loaiSP.GetValueOrDefault(item.MaLSP);
                item.DonViTinh = donViTinh.GetValueOrDefault(item.MaDV);
            }
            return dsSanPham;
        }

        public SanPham? SanPham_CT(byte maSP)
        {
            var sp = SanPham.FromSqlRaw("EXEC SanPham_CT @MaSP", new SqlParameter("@MaSP", maSP))
                            .ToList().FirstOrDefault();
            if (sp != null)
            {
                sp.NhomSP = NhomSP_CT(sp.MaNSP);
                sp.LoaiSP = LoaiSP_CT(sp.MaLSP);
                sp.DonViTinh = DonViTinh_CT(sp.MaDV);
            }
            return sp;
        }

        // Trả về mã sản phẩm do database cấp
        public byte SanPham_Them(SanPham sp) =>
            (byte)ExecProcScalarInt("SanPham_Them",
                new SqlParameter("@TenSP", sp.TenSP),
                new SqlParameter("@DonGia", sp.DonGia),
                new SqlParameter("@AnhDD", (object?)sp.AnhDD ?? DBNull.Value),
                new SqlParameter("@MoTaTT", (object?)sp.MoTaTT ?? DBNull.Value),
                new SqlParameter("@ThongTinCT", (object?)sp.ThongTinCT ?? DBNull.Value),
                new SqlParameter("@MaNSP", sp.MaNSP),
                new SqlParameter("@MaLSP", sp.MaLSP),
                new SqlParameter("@MaDV", sp.MaDV),
                new SqlParameter("@TrangThai", sp.TrangThai));

        public int SanPham_Sua(SanPham sp) =>
            ExecProcNonQuery("SanPham_Sua",
                new SqlParameter("@MaSP", sp.MaSP),
                new SqlParameter("@TenSP", sp.TenSP),
                new SqlParameter("@DonGia", sp.DonGia),
                new SqlParameter("@AnhDD", (object?)sp.AnhDD ?? DBNull.Value),
                new SqlParameter("@MoTaTT", (object?)sp.MoTaTT ?? DBNull.Value),
                new SqlParameter("@ThongTinCT", (object?)sp.ThongTinCT ?? DBNull.Value),
                new SqlParameter("@MaNSP", sp.MaNSP),
                new SqlParameter("@MaLSP", sp.MaLSP),
                new SqlParameter("@MaDV", sp.MaDV),
                new SqlParameter("@TrangThai", sp.TrangThai));

        public int SanPham_Xoa(byte maSP) =>
            ExecProcNonQuery("SanPham_Xoa", new SqlParameter("@MaSP", maSP));
        #endregion

        #region --- 05. TINH CRUD ---
        public List<Tinh> Tinh_DS() =>
            Tinh.FromSqlRaw("EXEC Tinh_DS").ToList();

        public Tinh? Tinh_CT(byte maTinh) =>
            Tinh.FromSqlRaw("EXEC Tinh_CT @MaTinh", new SqlParameter("@MaTinh", maTinh))
                .ToList().FirstOrDefault();

        public int Tinh_Them(Tinh t) =>
            ExecProcNonQuery("Tinh_Them", new SqlParameter("@TenTinh", t.TenTinh));

        public int Tinh_Sua(Tinh t) =>
            ExecProcNonQuery("Tinh_Sua",
                new SqlParameter("@MaTinh", t.MaTinh),
                new SqlParameter("@TenTinh", t.TenTinh));

        public int Tinh_Xoa(byte maTinh) =>
            ExecProcNonQuery("Tinh_Xoa", new SqlParameter("@MaTinh", maTinh));
        #endregion

        #region --- 06. XAPHUONG CRUD ---
        public List<XaPhuong> XaPhuong_DS()
        {
            var dsXaPhuong = XaPhuong.FromSqlRaw("EXEC XaPhuong_DS").ToList();
            var tinh = Tinh_DS().ToDictionary(x => x.MaTinh);
            foreach (var item in dsXaPhuong) item.Tinh = tinh.GetValueOrDefault(item.MaTinh);
            return dsXaPhuong;
        }

        public XaPhuong? XaPhuong_CT(int maXP)
        {
            var xp = XaPhuong.FromSqlRaw("EXEC XaPhuong_CT @MaXP", new SqlParameter("@MaXP", maXP))
                             .ToList().FirstOrDefault();
            if (xp != null) xp.Tinh = Tinh_CT(xp.MaTinh);
            return xp;
        }

        public int XaPhuong_Them(XaPhuong xp) =>
            ExecProcNonQuery("XaPhuong_Them",
                new SqlParameter("@TenXP", xp.TenXP),
                new SqlParameter("@MaTinh", xp.MaTinh));

        public int XaPhuong_Sua(XaPhuong xp) =>
            ExecProcNonQuery("XaPhuong_Sua",
                new SqlParameter("@MaXP", xp.MaXP),
                new SqlParameter("@TenXP", xp.TenXP),
                new SqlParameter("@MaTinh", xp.MaTinh));

        public int XaPhuong_Xoa(int maXP) =>
            ExecProcNonQuery("XaPhuong_Xoa", new SqlParameter("@MaXP", maXP));

        // Tìm xã/phường theo tên + mã tỉnh, nếu chưa có thì tự động thêm mới từ bàn phím
        public int XaPhuong_TimHoacThem(string tenXP, byte maTinh)
        {
            string chuan = tenXP.Trim();
            var tonTai = XaPhuong_DS()
                .FirstOrDefault(x => x.MaTinh == maTinh && x.TenXP.Equals(chuan, StringComparison.OrdinalIgnoreCase));

            if (tonTai != null) return tonTai.MaXP;

            XaPhuong_Them(new XaPhuong { TenXP = chuan, MaTinh = maTinh });
            var moi = XaPhuong_DS()
                .FirstOrDefault(x => x.MaTinh == maTinh && x.TenXP.Equals(chuan, StringComparison.OrdinalIgnoreCase));
            return moi?.MaXP ?? 1;
        }
        #endregion

        #region --- 07. PHONGBAN CRUD ---
        public List<PhongBan> PhongBan_DS() =>
            PhongBan.FromSqlRaw("EXEC PhongBan_DS").ToList();

        public PhongBan? PhongBan_CT(byte maPB) =>
            PhongBan.FromSqlRaw("EXEC PhongBan_CT @MaPB", new SqlParameter("@MaPB", maPB))
                    .ToList().FirstOrDefault();

        public int PhongBan_Them(PhongBan pb) =>
            ExecProcNonQuery("PhongBan_Them", new SqlParameter("@TenPB", pb.TenPB));

        public int PhongBan_Sua(PhongBan pb) =>
            ExecProcNonQuery("PhongBan_Sua",
                new SqlParameter("@MaPB", pb.MaPB),
                new SqlParameter("@TenPB", pb.TenPB));

        public int PhongBan_Xoa(byte maPB) =>
            ExecProcNonQuery("PhongBan_Xoa", new SqlParameter("@MaPB", maPB));
        #endregion

        #region --- 08. NHANVIEN CRUD & LOGIN ---
        public List<NhanVien> NhanVien_DS()
        {
            var dsNhanVien = NhanVien.FromSqlRaw("EXEC NhanVien_DS").ToList();
            var phongBan = PhongBan_DS().ToDictionary(x => x.MaPB);
            foreach (var item in dsNhanVien) item.PhongBan = phongBan.GetValueOrDefault(item.MaPB);
            return dsNhanVien;
        }

        public NhanVien? NhanVien_CT(byte maNV)
        {
            var nv = NhanVien.FromSqlRaw("EXEC NhanVien_CT @MaNV", new SqlParameter("@MaNV", maNV))
                             .ToList().FirstOrDefault();
            if (nv != null) nv.PhongBan = PhongBan_CT(nv.MaPB);
            return nv;
        }

        public NhanVien? NhanVien_DangNhap(string tenDN, string matKhau)
        {
            var nv = NhanVien.FirstOrDefault(x => x.TenDN == tenDN);
            if (nv != null && !PasswordHelper.KiemTra(nv.MatKhau, matKhau)) return null;
            if (nv != null) nv.PhongBan = PhongBan_CT(nv.MaPB);
            return nv;
        }

        public int NhanVien_Them(NhanVien nv) =>
            ExecProcNonQuery("NhanVien_Them",
                new SqlParameter("@HoNV", nv.HoNV),
                new SqlParameter("@TenNV", nv.TenNV),
                new SqlParameter("@DienThoai", (object?)nv.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)nv.Email ?? DBNull.Value),
                new SqlParameter("@TenDN", nv.TenDN),
                new SqlParameter("@MatKhau", PasswordHelper.MaHoa(nv.MatKhau)),
                new SqlParameter("@AnhNV", (object?)nv.AnhNV ?? DBNull.Value),
                new SqlParameter("@MaPB", nv.MaPB));

        // Bỏ trống mật khẩu = giữ nguyên mật khẩu cũ
        public int NhanVien_Sua(NhanVien nv)
        {
            string matKhauLuu = string.IsNullOrWhiteSpace(nv.MatKhau)
                ? NhanVien.AsNoTracking().Where(x => x.MaNV == nv.MaNV).Select(x => x.MatKhau).First()
                : PasswordHelper.MaHoa(nv.MatKhau.Trim());

            return ExecProcNonQuery("NhanVien_Sua",
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@HoNV", nv.HoNV),
                new SqlParameter("@TenNV", nv.TenNV),
                new SqlParameter("@DienThoai", (object?)nv.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)nv.Email ?? DBNull.Value),
                new SqlParameter("@TenDN", nv.TenDN),
                new SqlParameter("@MatKhau", matKhauLuu),
                new SqlParameter("@AnhNV", (object?)nv.AnhNV ?? DBNull.Value),
                new SqlParameter("@MaPB", nv.MaPB));
        }

        public int NhanVien_Xoa(byte maNV) =>
            ExecProcNonQuery("NhanVien_Xoa", new SqlParameter("@MaNV", maNV));
        #endregion

        #region --- 09 & 10. QUYEN & PHANQUYEN ---
        public List<Quyen> Quyen_DS() =>
            Quyen.FromSqlRaw("EXEC Quyen_DS").ToList();

        public Quyen? Quyen_CT(byte maQuyen) =>
            Quyen.FromSqlRaw("EXEC Quyen_CT @MaQuyen", new SqlParameter("@MaQuyen", maQuyen))
                 .ToList().FirstOrDefault();

        public int Quyen_Them(Quyen q) =>
            ExecProcNonQuery("Quyen_Them",
                new SqlParameter("@TenQuyen", q.TenQuyen),
                new SqlParameter("@MoTa", (object?)q.MoTa ?? DBNull.Value));

        public int Quyen_Sua(Quyen q) =>
            ExecProcNonQuery("Quyen_Sua",
                new SqlParameter("@MaQuyen", q.MaQuyen),
                new SqlParameter("@TenQuyen", q.TenQuyen),
                new SqlParameter("@MoTa", (object?)q.MoTa ?? DBNull.Value));

        public int Quyen_Xoa(byte maQuyen) =>
            ExecProcNonQuery("Quyen_Xoa", new SqlParameter("@MaQuyen", maQuyen));

        public List<PhanQuyen> PhanQuyen_DS()
        {
            var ds = PhanQuyen.FromSqlRaw("EXEC PhanQuyen_DS").ToList();
            var quyen = Quyen_DS().ToDictionary(x => x.MaQuyen);
            var nhanVien = NhanVien_DS().ToDictionary(x => x.MaNV);
            foreach (var item in ds)
            {
                item.Quyen = quyen.GetValueOrDefault(item.MaQuyen);
                item.NhanVien = nhanVien.GetValueOrDefault(item.MaNV);
            }
            return ds;
        }

        // Lấy danh sách quyền của 1 nhân viên (dùng khi đăng nhập AdminController)
        public List<PhanQuyen> PhanQuyen_TheoNV(byte maNV)
        {
            var ds = PhanQuyen.FromSqlRaw("EXEC PhanQuyen_TheoNV @MaNV", new SqlParameter("@MaNV", maNV)).ToList();
            foreach (var item in ds) item.Quyen = Quyen_CT(item.MaQuyen);
            return ds;
        }

        public int PhanQuyen_Them(byte maQuyen, byte maNV) =>
            ExecProcNonQuery("PhanQuyen_Them",
                new SqlParameter("@MaQuyen", maQuyen),
                new SqlParameter("@MaNV", maNV));

        public int PhanQuyen_Xoa(byte maQuyen, byte maNV) =>
            ExecProcNonQuery("PhanQuyen_Xoa",
                new SqlParameter("@MaQuyen", maQuyen),
                new SqlParameter("@MaNV", maNV));
        #endregion

        #region --- 11. NHACC ---
        public List<NhaCC> NhaCC_DS()
        {
            var ds = NhaCC.FromSqlRaw("EXEC NhaCC_DS").ToList();
            var xaPhuong = XaPhuong_DS().ToDictionary(x => x.MaXP);
            foreach (var item in ds) item.XaPhuong = xaPhuong.GetValueOrDefault(item.MaXP);
            return ds;
        }

        public NhaCC? NhaCC_CT(byte maNCC)
        {
            var ncc = NhaCC.FromSqlRaw("EXEC NhaCC_CT @MaNCC", new SqlParameter("@MaNCC", maNCC))
                             .ToList().FirstOrDefault();
            if (ncc != null) ncc.XaPhuong = XaPhuong_CT(ncc.MaXP);
            return ncc;
        }

        public int NhaCC_Them(NhaCC ncc) =>
            ExecProcNonQuery("NhaCC_Them",
                new SqlParameter("@TenNCC", ncc.TenNCC),
                new SqlParameter("@DienThoai", (object?)ncc.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)ncc.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object?)ncc.DiaChi ?? DBNull.Value),
                new SqlParameter("@MaXP", ncc.MaXP));

        public int NhaCC_Sua(NhaCC ncc) =>
            ExecProcNonQuery("NhaCC_Sua",
                new SqlParameter("@MaNCC", ncc.MaNCC),
                new SqlParameter("@TenNCC", ncc.TenNCC),
                new SqlParameter("@DienThoai", (object?)ncc.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)ncc.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object?)ncc.DiaChi ?? DBNull.Value),
                new SqlParameter("@MaXP", ncc.MaXP));

        public int NhaCC_Xoa(byte maNCC) =>
            ExecProcNonQuery("NhaCC_Xoa", new SqlParameter("@MaNCC", maNCC));
        #endregion

        #region --- 12 & 13. DONMH & CTMH ---
        public List<DonMH> DonMH_DS()
        {
            var ds = DonMH.FromSqlRaw("EXEC DonMH_DS").ToList();
            var nhanVien = NhanVien_DS().ToDictionary(x => x.MaNV);
            var nhaCC = NhaCC_DS().ToDictionary(x => x.MaNCC);
            foreach (var item in ds)
            {
                item.NhanVien = nhanVien.GetValueOrDefault(item.MaNV);
                item.NhaCC = nhaCC.GetValueOrDefault(item.MaNCC);
            }
            return ds;
        }

        public DonMH? DonMH_CT(byte maDMH)
        {
            var dmh = DonMH.FromSqlRaw("EXEC DonMH_CT @MaDMH", new SqlParameter("@MaDMH", maDMH))
                             .ToList().FirstOrDefault();
            if (dmh != null)
            {
                dmh.NhanVien = NhanVien_CT(dmh.MaNV);
                dmh.NhaCC = NhaCC_CT(dmh.MaNCC);
                dmh.CTMHs = CTMH_DS(dmh.MaDMH);
            }
            return dmh;
        }

        public byte DonMH_Them(DonMH dmh) =>
            (byte)ExecProcScalarInt("DonMH_Them",
                new SqlParameter("@NgayDat", dmh.NgayDat),
                new SqlParameter("@NgayGiao", (object?)dmh.NgayGiao ?? DBNull.Value),
                new SqlParameter("@MaNV", dmh.MaNV),
                new SqlParameter("@MaNCC", dmh.MaNCC));

        public int DonMH_Sua(DonMH dmh) =>
            ExecProcNonQuery("DonMH_Sua",
                new SqlParameter("@MaDMH", dmh.MaDMH),
                new SqlParameter("@NgayDat", dmh.NgayDat),
                new SqlParameter("@NgayGiao", (object?)dmh.NgayGiao ?? DBNull.Value),
                new SqlParameter("@MaNV", dmh.MaNV),
                new SqlParameter("@MaNCC", dmh.MaNCC));

        public int DonMH_Xoa(byte maDMH) =>
            ExecProcNonQuery("DonMH_Xoa", new SqlParameter("@MaDMH", maDMH));

        public List<CTMH> CTMH_DS(byte maDMH)
        {
            var ds = CTMH.FromSqlRaw("EXEC CTMH_DS @MaDMH", new SqlParameter("@MaDMH", maDMH)).ToList();
            var sanPham = SanPham_DS().ToDictionary(x => x.MaSP);
            foreach (var item in ds) item.SanPham = sanPham.GetValueOrDefault(item.MaSP);
            return ds;
        }

        public int CTMH_Them(CTMH ct) =>
            ExecProcNonQuery("CTMH_Them",
                new SqlParameter("@MaDMH", ct.MaDMH),
                new SqlParameter("@MaSP", ct.MaSP),
                new SqlParameter("@SLM", ct.SLM),
                new SqlParameter("@DGM", ct.DGM));

        public int CTMH_Sua(CTMH ct) =>
            ExecProcNonQuery("CTMH_Sua",
                new SqlParameter("@MaDMH", ct.MaDMH),
                new SqlParameter("@MaSP", ct.MaSP),
                new SqlParameter("@SLM", ct.SLM),
                new SqlParameter("@DGM", ct.DGM));

        public int CTMH_Xoa(byte maDMH, byte maSP) =>
            ExecProcNonQuery("CTMH_Xoa",
                new SqlParameter("@MaDMH", maDMH),
                new SqlParameter("@MaSP", maSP));
        #endregion

        #region --- 14. KHACHHANG ---
        public List<KhachHang> KhachHang_DS()
        {
            var ds = KhachHang.FromSqlRaw("EXEC KhachHang_DS").ToList();
            var xaPhuong = XaPhuong_DS().ToDictionary(x => x.MaXP);
            foreach (var item in ds) item.XaPhuong = xaPhuong.GetValueOrDefault(item.MaXP);
            return ds;
        }

        public KhachHang? KhachHang_CT(int maKH)
        {
            var kh = KhachHang.FromSqlRaw("EXEC KhachHang_CT @MaKH", new SqlParameter("@MaKH", maKH))
                              .ToList().FirstOrDefault();
            if (kh != null) kh.XaPhuong = XaPhuong_CT(kh.MaXP);
            return kh;
        }

        public KhachHang? KhachHang_DangNhap(string tenDN, string matKhau)
        {
            // Tài khoản khách vãng lai chỉ để lưu đơn hàng, không được đăng nhập
            if (tenDN.StartsWith("guest_", StringComparison.OrdinalIgnoreCase)) return null;

            var kh = KhachHang.FirstOrDefault(x => x.TenDN == tenDN);
            if (kh != null && !PasswordHelper.KiemTra(kh.MatKhau, matKhau)) return null;
            if (kh != null) kh.XaPhuong = XaPhuong_CT(kh.MaXP);
            return kh;
        }

        public int KhachHang_Them(KhachHang kh) =>
            ExecProcNonQuery("KhachHang_Them",
                new SqlParameter("@HoKH", kh.HoKH),
                new SqlParameter("@TenKH", kh.TenKH),
                new SqlParameter("@DienThoai", (object?)kh.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)kh.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object?)kh.DiaChi ?? DBNull.Value),
                new SqlParameter("@MaXP", kh.MaXP),
                new SqlParameter("@TenDN", kh.TenDN),
                new SqlParameter("@MatKhau", PasswordHelper.MaHoa(kh.MatKhau)));

        // Bỏ trống mật khẩu = giữ nguyên mật khẩu cũ
        public int KhachHang_Sua(KhachHang kh)
        {
            string matKhauLuu = string.IsNullOrWhiteSpace(kh.MatKhau)
                ? KhachHang.AsNoTracking().Where(x => x.MaKH == kh.MaKH).Select(x => x.MatKhau).First()
                : PasswordHelper.MaHoa(kh.MatKhau.Trim());

            return ExecProcNonQuery("KhachHang_Sua",
                new SqlParameter("@MaKH", kh.MaKH),
                new SqlParameter("@HoKH", kh.HoKH),
                new SqlParameter("@TenKH", kh.TenKH),
                new SqlParameter("@DienThoai", (object?)kh.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)kh.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object?)kh.DiaChi ?? DBNull.Value),
                new SqlParameter("@MaXP", kh.MaXP),
                new SqlParameter("@TenDN", kh.TenDN),
                new SqlParameter("@MatKhau", matKhauLuu));
        }

        public int KhachHang_Xoa(int maKH) =>
            ExecProcNonQuery("KhachHang_Xoa", new SqlParameter("@MaKH", maKH));
        #endregion

        #region --- 15 & 16. DONBH & CTBH ---
        public List<DonBH> DonBH_DS()
        {
            var ds = DonBH.FromSqlRaw("EXEC DonBH_DS").ToList();
            var xaPhuong = XaPhuong_DS().ToDictionary(x => x.MaXP);
            var nhanVien = NhanVien_DS().ToDictionary(x => x.MaNV);
            var khachHang = KhachHang_DS().ToDictionary(x => x.MaKH);
            foreach (var item in ds)
            {
                item.XaPhuong = xaPhuong.GetValueOrDefault(item.MaXP);
                item.NhanVien = nhanVien.GetValueOrDefault(item.MaNV);
                item.KhachHang = khachHang.GetValueOrDefault(item.MaKH);
            }
            return ds;
        }

        public DonBH? DonBH_CT(int maDBH)
        {
            var dbh = DonBH.FromSqlRaw("EXEC DonBH_CT @MaDBH", new SqlParameter("@MaDBH", maDBH))
                             .ToList().FirstOrDefault();
            if (dbh != null)
            {
                dbh.XaPhuong = XaPhuong_CT(dbh.MaXP);
                dbh.NhanVien = NhanVien_CT(dbh.MaNV);
                dbh.KhachHang = KhachHang_CT(dbh.MaKH);
                dbh.CTBHs = CTBH_DS(dbh.MaDBH);
            }
            return dbh;
        }

        public int DonBH_Them(DonBH dbh) =>
            ExecProcScalarInt("DonBH_Them",
                new SqlParameter("@NgayDat", dbh.NgayDat),
                new SqlParameter("@NgayGiao", (object?)dbh.NgayGiao ?? DBNull.Value),
                new SqlParameter("@DCGH", (object?)dbh.DCGH ?? DBNull.Value),
                new SqlParameter("@MaXP", dbh.MaXP),
                new SqlParameter("@MaNV", dbh.MaNV),
                new SqlParameter("@MaKH", dbh.MaKH),
                new SqlParameter("@PhiShip", dbh.PhiShip),
                new SqlParameter("@TenNguoiNhan", (object?)dbh.TenNguoiNhan ?? DBNull.Value),
                new SqlParameter("@DienThoaiNhan", (object?)dbh.DienThoaiNhan ?? DBNull.Value));

        public int DonBH_Sua(DonBH dbh) =>
            ExecProcNonQuery("DonBH_Sua",
                new SqlParameter("@MaDBH", dbh.MaDBH),
                new SqlParameter("@NgayDat", dbh.NgayDat),
                new SqlParameter("@NgayGiao", (object?)dbh.NgayGiao ?? DBNull.Value),
                new SqlParameter("@DCGH", (object?)dbh.DCGH ?? DBNull.Value),
                new SqlParameter("@MaXP", dbh.MaXP),
                new SqlParameter("@MaNV", dbh.MaNV),
                new SqlParameter("@MaKH", dbh.MaKH),
                new SqlParameter("@TrangThai", (object?)dbh.TrangThai ?? "Chờ xác nhận"),
                new SqlParameter("@LyDoHuy", (object?)dbh.LyDoHuy ?? DBNull.Value));

        public int DonBH_CapNhatTrangThai(int maDBH, string trangThai) =>
            ExecProcNonQuery("DonBH_CapNhatTrangThai",
                new SqlParameter("@MaDBH", maDBH),
                new SqlParameter("@TrangThai", trangThai));

        public int DonBH_HuyDon(int maDBH, string lyDoHuy) =>
            ExecProcNonQuery("DonBH_HuyDon",
                new SqlParameter("@MaDBH", maDBH),
                new SqlParameter("@LyDoHuy", lyDoHuy));

        public int DonBH_Xoa(int maDBH) =>
            ExecProcNonQuery("DonBH_Xoa", new SqlParameter("@MaDBH", maDBH));

        public List<CTBH> CTBH_DS(int maDBH)
        {
            var ds = CTBH.FromSqlRaw("EXEC CTBH_DS @MaDBH", new SqlParameter("@MaDBH", maDBH)).ToList();
            var sanPham = SanPham_DS().ToDictionary(x => x.MaSP);
            foreach (var item in ds) item.SanPham = sanPham.GetValueOrDefault(item.MaSP);
            return ds;
        }

        public int CTBH_Them(CTBH ct) =>
            ExecProcNonQuery("CTBH_Them",
                new SqlParameter("@MaDBH", ct.MaDBH),
                new SqlParameter("@MaSP", ct.MaSP),
                new SqlParameter("@SLB", ct.SLB),
                new SqlParameter("@DGB", ct.DGB));

        public int CTBH_Sua(CTBH ct) =>
            ExecProcNonQuery("CTBH_Sua",
                new SqlParameter("@MaDBH", ct.MaDBH),
                new SqlParameter("@MaSP", ct.MaSP),
                new SqlParameter("@SLB", ct.SLB),
                new SqlParameter("@DGB", ct.DGB));

        public int CTBH_Xoa(int maDBH, byte maSP) =>
            ExecProcNonQuery("CTBH_Xoa",
                new SqlParameter("@MaDBH", maDBH),
                new SqlParameter("@MaSP", maSP));
        #endregion
    }
}