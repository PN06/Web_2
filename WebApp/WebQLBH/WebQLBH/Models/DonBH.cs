using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("DonBH")]
    public class DonBH
    {
        [Key]
        [Display(Name = "Mã đơn bán hàng")]
        public byte MaDBH { get; set; }

        [Required]
        [Display(Name = "Ngày đặt")]
        public DateTime NgayDat { get; set; } = DateTime.Now;

        [Display(Name = "Ngày giao")]
        public DateTime? NgayGiao { get; set; }

        [StringLength(150)]
        [Display(Name = "Địa chỉ giao hàng")]
        public string? DCGH { get; set; }

        [Required]
        [Display(Name = "Xã/Phường giao")]
        public byte MaXP { get; set; }

        [Required]
        [Display(Name = "Nhân viên duyệt")]
        public byte MaNV { get; set; }

        [Required]
        [Display(Name = "Khách hàng")]
        public byte MaKH { get; set; }

        [ForeignKey("MaXP")]
        public virtual XaPhuong? XaPhuong { get; set; }

        [ForeignKey("MaNV")]
        public virtual NhanVien? NhanVien { get; set; }

        [ForeignKey("MaKH")]
        public virtual KhachHang? KhachHang { get; set; }

        public virtual ICollection<CTBH>? CTBHs { get; set; }

        public string TrangThai { get; set; } = "Chờ xác nhận";
        public string? LyDoHuy { get; set; }

        [Column(TypeName = "money")]
        [Display(Name = "Phí vận chuyển")]
        public decimal PhiShip { get; set; }

        [StringLength(60)]
        [Display(Name = "Người nhận")]
        public string? TenNguoiNhan { get; set; }

        [StringLength(15)]
        [Display(Name = "SĐT người nhận")]
        public string? DienThoaiNhan { get; set; }
    }
}